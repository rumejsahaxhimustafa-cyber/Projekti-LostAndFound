
using LostAndFound.Business.DTOs;
using LostAndFound.Business.Interfaces;
using LostAndFound.Business.Factories;
using LostAndFound.Business.Strategies;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Interfaces;

namespace LostAndFound.Business.Services;

public class FoundItemService : IFoundItemService
{
    private readonly IFoundItemRepository _repository;
    private readonly FoundItemFactory _factory;

    public FoundItemService(
        IFoundItemRepository repository,
        FoundItemFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public async Task<IEnumerable<FoundItemDto>> GetAllAsync()
    {
        var items = await _repository.GetAllWithCategoryAsync();

        return items.Select(MapToDto).ToList();
    }

    public async Task<FoundItemDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdWithCategoryAsync(id);

        return item == null ? null : MapToDto(item);
    }

    public async Task<IEnumerable<FoundItemDto>> SearchAsync(
        string searchTerm)
    {
        var items = await _repository.GetAllWithCategoryAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return items.Select(MapToDto).ToList();

        var titleContext =
            new ItemSearchContext(new SearchByTitleStrategy());

        var locationContext =
            new ItemSearchContext(new SearchByLocationStrategy());

        var categoryContext =
            new ItemSearchContext(new SearchByCategoryStrategy());

        var results = items.Where(item =>
            titleContext.Search(
                item.Title,
                item.Description,
                item.Location,
                item.Category?.Name ?? string.Empty,
                searchTerm)
            ||
            locationContext.Search(
                item.Title,
                item.Description,
                item.Location,
                item.Category?.Name ?? string.Empty,
                searchTerm)
            ||
            categoryContext.Search(
                item.Title,
                item.Description,
                item.Location,
                item.Category?.Name ?? string.Empty,
                searchTerm)
        );

        return results.Select(MapToDto).ToList();
    }

    public async Task CreateAsync(FoundItemDto item)
    {
        var foundItem = _factory.CreateItem(
            item.Title,
            item.Description,
            item.Location,
            item.ImageUrl ?? string.Empty,
            item.FoundDate,
            item.UserId,
            item.CategoryId);

        await _repository.AddAsync(foundItem);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateAsync(FoundItemDto item)
    {
        var existingItem = await _repository.GetByIdAsync(item.Id);

        if (existingItem == null)
            throw new Exception("Sendi i gjetur nuk u gjet.");

        existingItem.Title = item.Title;
        existingItem.Description = item.Description;
        existingItem.Location = item.Location;
        existingItem.ImageUrl = item.ImageUrl ?? string.Empty;
        existingItem.Status = item.Status ?? "Available";
        existingItem.CategoryId = item.CategoryId;

        _repository.Update(existingItem);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            throw new Exception("Sendi i gjetur nuk u gjet.");

        _repository.Delete(item);
        await _repository.SaveChangesAsync();
    }

    private static FoundItemDto MapToDto(FoundItem item)
    {
        return new FoundItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            FoundDate = item.FoundDate,
            Location = item.Location,
            ImageUrl = item.ImageUrl,
            Status = item.Status,
            UserId = item.UserId,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name ?? string.Empty
        };
    }
}
