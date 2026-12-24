
using Microsoft.EntityFrameworkCore;
using LostAndFound.Data.Context;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Interfaces;

namespace LostAndFound.Data.Repositories;

public class FoundItemRepository
    : GenericRepository<FoundItem>, IFoundItemRepository
{
    public FoundItemRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<FoundItem>> SearchAsync(
        string searchTerm)
    {
        return await _dbSet
            .Where(item =>
                item.Title.Contains(searchTerm) ||
                item.Description.Contains(searchTerm) ||
                item.Location.Contains(searchTerm))
            .ToListAsync();
    }

    public async Task<IEnumerable<FoundItem>> GetByUserIdAsync(
        int userId)
    {
        return await _dbSet
            .Where(item => item.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<FoundItem>> GetAllWithCategoryAsync()
    {
        return await _dbSet
            .Include(item => item.Category)
            .ToListAsync();
    }

    public async Task<FoundItem?> GetByIdWithCategoryAsync(int id)
    {
        return await _dbSet
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);
    }
}
