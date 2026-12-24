
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Interfaces;

public interface ILostItemService
{
    Task<IEnumerable<LostItemDto>> GetAllAsync();

    Task<LostItemDto?> GetByIdAsync(int id);

    Task<IEnumerable<LostItemDto>> SearchAsync(string searchTerm);

    Task CreateAsync(LostItemDto item);

    Task UpdateAsync(LostItemDto item);

    Task DeleteAsync(int id);
}
