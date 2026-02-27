using NewsPlatform.Application.Common;
using NewsPlatform.Application.DTOs.User;

namespace NewsPlatform.Application.Services;

public interface IUserService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<UserDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<Result> AssignRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task<Result> RemoveRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task<Result> DeactivateAsync(Guid userId, CancellationToken cancellationToken = default);
}
