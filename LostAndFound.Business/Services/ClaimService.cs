
using LostAndFound.Business.DTOs;
using LostAndFound.Business.Interfaces;
using LostAndFound.Business.Observers;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Enums;
using LostAndFound.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LostAndFound.Business.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _repository;
    private readonly ClaimStatusObserver _statusObserver;

    public ClaimService(
        IClaimRepository repository,
        ClaimStatusObserver statusObserver)
    {
        _repository = repository;
        _statusObserver = statusObserver;
    }

    public async Task<IEnumerable<ClaimDto>> GetAllAsync()
    {
        var claims = await _repository.GetAllAsync();

        return claims.Select(MapToDto);
    }

    public async Task<ClaimDto?> GetByIdAsync(int id)
    {
        var claim = await _repository.GetByIdAsync(id);

        return claim == null ? null : MapToDto(claim);
    }

    public async Task CreateAsync(ClaimDto claim)
    {
        var newClaim = new Claim
        {
            Message = claim.Message,
            ClaimDate = DateTime.UtcNow,
            Status = ClaimStatus.Pending.ToString(),
            UserId = claim.UserId,
            FoundItemId = claim.FoundItemId
        };

        await _repository.AddAsync(newClaim);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, string status)
    {
        var claim = await _repository.GetByIdAsync(id);

        if (claim == null)
            throw new Exception("Kërkesa nuk u gjet.");

        if (!Enum.TryParse<ClaimStatus>(
                status, true, out var newStatus) ||
            !Enum.IsDefined(newStatus))
        {
            throw new ArgumentException("Statusi i kërkesës nuk është valid.");
        }

        claim.Status = newStatus.ToString();

        _repository.Update(claim);
        await _repository.SaveChangesAsync();

        await _statusObserver.NotifyStatusChangedAsync(MapToDto(claim));
    }

    private static ClaimDto MapToDto(Claim claim)
    {
        return new ClaimDto
        {
            Id = claim.Id,
            Message = claim.Message,
            ClaimDate = claim.ClaimDate,
            Status = claim.Status,
            UserId = claim.UserId,
            UserName = claim.User?.FullName ?? $"Përdoruesi #{claim.UserId}",
            FoundItemId = claim.FoundItemId,
            FoundItemTitle = claim.FoundItem?.Title ?? $"Sendi #{claim.FoundItemId}"
        };
    }
}
