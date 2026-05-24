using ApiBoilerplate.Models;
using ApiBoilerplate.Repositories;
using ApiBoilerplate.Services;
using Moq;
using Xunit;

namespace ApiBoilerplate.Tests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _repoMock = new Mock<IUserRepository>();
        _service = new UserService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        var users = new List<User>
        {
            new() { Id = 1, Name = "Alice", Email = "alice@example.com" },
            new() { Id = 2, Name = "Bob", Email = "bob@example.com" }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task CreateAsync_NormalizesEmailToLowercase()
    {
        var request = new CreateUserRequest { Name = "Alice", Email = "Alice@Example.COM" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<User>()))
                 .ReturnsAsync((User u) => u);

        var result = await _service.CreateAsync(request);

        Assert.Equal("alice@example.com", result.Email);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenUserNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var result = await _service.UpdateAsync(99, new UpdateUserRequest { Name = "X", Email = "x@x.com" });

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenUserNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenUserExists()
    {
        var user = new User { Id = 1, Name = "Old", Email = "old@example.com" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(1, new UpdateUserRequest { Name = "New", Email = "new@example.com" });

        Assert.True(result);
    }
}
