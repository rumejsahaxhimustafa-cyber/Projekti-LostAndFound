
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetUserByIdAsync(int id);

    Task<IEnumerable<UserDto>> GetAllUsersAsync();
}
