using AgricultureMarketplace.Application.DTOs.Users;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(Guid id);

    Task<UserDto> CreateAsync(CreateUserDto dto);

    Task UpdateAsync(Guid id, UpdateUserDto dto);

    Task DisableAsync(Guid id);

    Task EnableAsync(Guid id);

    Task DeleteAsync(Guid id);

    Task<UserStatisticsDto> GetStatisticsAsync();
}
