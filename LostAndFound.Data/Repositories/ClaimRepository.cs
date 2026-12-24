using LostAndFound.Data.Context;
using LostAndFound.Domain.Entities;
using LostAndFound.Domain.Interfaces;

namespace LostAndFound.Data.Repositories;

public class ClaimRepository : GenericRepository<Claim>, IClaimRepository
{
    public ClaimRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}