
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Interfaces;

public interface IClaimService
{
    Task<IEnumerable<ClaimDto>> GetAllAsync();

    Task<ClaimDto?> GetByIdAsync(int id);

    Task CreateAsync(ClaimDto claim);

    Task UpdateStatusAsync(int id, string status);
}
