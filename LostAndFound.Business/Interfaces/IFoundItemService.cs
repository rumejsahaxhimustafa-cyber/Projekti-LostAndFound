
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Interfaces;

public interface IFoundItemService
{
    Task<IEnumerable<FoundItemDto>> GetAllAsync();

    Task<FoundItemDto?> GetByIdAsync(int id);

    Task<IEnumerable<FoundItemDto>> SearchAsync(string searchTerm);

    Task CreateAsync(FoundItemDto item);

    Task UpdateAsync(FoundItemDto item);

    Task DeleteAsync(int id);
}
