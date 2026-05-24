using ApiBoilerplate.Models;

namespace ApiBoilerplate.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(CreateUserRequest request);
    Task<bool> UpdateAsync(int id, UpdateUserRequest request);
    Task<bool> DeleteAsync(int id);
}

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<User>> GetAllAsync() => _repo.GetAllAsync();

    public Task<User?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task<User> CreateAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            CreatedAt = DateTime.UtcNow
        };
        return await _repo.AddAsync(user);
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserRequest request)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return false;
        user.Name = request.Name.Trim();
        user.Email = request.Email.Trim().ToLowerInvariant();
        await _repo.UpdateAsync(user);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return false;
        await _repo.DeleteAsync(user);
        return true;
    }
}
