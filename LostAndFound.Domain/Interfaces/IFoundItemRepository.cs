
using LostAndFound.Domain.Entities;

namespace LostAndFound.Domain.Interfaces;

public interface IFoundItemRepository : IRepository<FoundItem>
{
    Task<IEnumerable<FoundItem>> SearchAsync(string searchTerm);

    Task<IEnumerable<FoundItem>> GetByUserIdAsync(int userId);

    Task<IEnumerable<FoundItem>> GetAllWithCategoryAsync();

    Task<FoundItem?> GetByIdWithCategoryAsync(int id);
}
