
using LostAndFound.Domain.Entities;

namespace LostAndFound.Domain.Interfaces;

public interface ILostItemRepository : IRepository<LostItem>
{
    Task<IEnumerable<LostItem>> SearchAsync(string searchTerm);

    Task<IEnumerable<LostItem>> GetByUserIdAsync(int userId);

    Task<IEnumerable<LostItem>> GetAllWithCategoryAsync();

    Task<LostItem?> GetByIdWithCategoryAsync(int id);
}
