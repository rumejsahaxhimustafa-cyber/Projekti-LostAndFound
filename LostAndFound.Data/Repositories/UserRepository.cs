using LostAndFound.Data.Context;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Interfaces;

namespace LostAndFound.Data.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}