
using LostAndFound.Business.DTOs;
using LostAndFound.Business.Interfaces;
using LostAndFound.Business.Factories;
using LostAndFound.Business.Strategies;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Interfaces;

namespace LostAndFound.Business.Services;

public class LostItemService : ILostItemService
{
    private readonly ILostItemRepository _repository;
    private readonly LostItemFactory _factory;

    public LostItemService(
        ILostItemRepository repository,
        LostItemFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public async Task<IEnumerable<LostItemDto>> GetAllAsync()
    {
        var items = await _repository.GetAllWithCategoryAsync();

        return items.Select(MapToDto).ToList();
    }

    public async Task<LostItemDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdWithCategoryAsync(id);

        return item == null ? null : MapToDto(item);
    }

    public async Task<IEnumerable<LostItemDto>> SearchAsync(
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

    public async Task CreateAsync(LostItemDto item)
    {
        var newItem = _factory.CreateItem(
            item.Title,
            item.Description,
            item.Location,
            item.ImageUrl ?? string.Empty,
            item.LostDate,
            item.UserId,
            item.CategoryId);

        await _repository.AddAsync(newItem);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateAsync(LostItemDto item)
    {
        var existingItem = await _repository.GetByIdAsync(item.Id);

        if (existingItem == null)
            return;

        existingItem.Title = item.Title;
        existingItem.Description = item.Description;
        existingItem.Location = item.Location;
        existingItem.ImageUrl = item.ImageUrl;
        existingItem.Status = item.Status;
        existingItem.CategoryId = item.CategoryId;

        _repository.Update(existingItem);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return;

        _repository.Delete(item);
        await _repository.SaveChangesAsync();
    }

    private static LostItemDto MapToDto(LostItem item)
    {
        return new LostItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            LostDate = item.LostDate,
            Location = item.Location,
            ImageUrl = item.ImageUrl,
            Status = item.Status,
            UserId = item.UserId,
            CategoryId = item.CategoryId,
            CategoryName = item.Category?.Name ?? string.Empty
        };
    }
}
