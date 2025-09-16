using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using MVCtemplate.Application.DTOs;
using MVCtemplate.Application.Interfaces;
using MVCtemplate.Application.Services;
using MVCtemplate.Core.Entities;
using Xunit;

namespace MVCtemplate.Tests.Unit.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly Mock<AutoMapper.IMapper> _mockMapper;
    private readonly UserService _userService;
    private readonly Fixture _fixture;

    public UserServiceTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _mockMapper = new Mock<AutoMapper.IMapper>();
        _userService = new UserService(_mockRepository.Object, _mockMapper.Object);
        _fixture = new Fixture();
    }

    [Fact]
    public async Task GetUsersAsync_ShouldReturnMappedUsers()
    {
        // Arrange
        var users = _fixture.CreateMany<User>(3).ToList();
        var userDtos = _fixture.CreateMany<UserDto>(3).ToList();
        
        _mockRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(users);
        _mockMapper.Setup(x => x.Map<IEnumerable<UserDto>>(users)).Returns(userDtos);

        // Act
        var result = await _userService.GetUsersAsync();

        // Assert
        result.Should().BeEquivalentTo(userDtos);
        _mockRepository.Verify(x => x.GetAllAsync(), Times.Once);
        _mockMapper.Verify(x => x.Map<IEnumerable<UserDto>>(users), Times.Once);
    }

    [Fact]
    public async Task GetUserByIdAsync_WhenUserExists_ShouldReturnMappedUser()
    {
        // Arrange
        var userId = _fixture.Create<int>();
        var user = _fixture.Create<User>();
        var userDto = _fixture.Create<UserDto>();
        
        _mockRepository.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);
        _mockMapper.Setup(x => x.Map<UserDto?>(user)).Returns(userDto);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        result.Should().BeEquivalentTo(userDto);
        _mockRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
        _mockMapper.Verify(x => x.Map<UserDto?>(user), Times.Once);
    }

    [Fact]
    public async Task GetUserByIdAsync_WhenUserDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var userId = _fixture.Create<int>();
        _mockRepository.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetUserByIdAsync(userId);

        // Assert
        result.Should().BeNull();
        _mockRepository.Verify(x => x.GetByIdAsync(userId), Times.Once);
        _mockMapper.Verify(x => x.Map<UserDto?>(null), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldMapAndSaveUser()
    {
        // Arrange
        var userDto = _fixture.Create<UserDto>();
        var user = _fixture.Create<User>();
        var createdUserDto = _fixture.Create<UserDto>();
        
        _mockMapper.Setup(x => x.Map<User>(userDto)).Returns(user);
        _mockMapper.Setup(x => x.Map<UserDto>(user)).Returns(createdUserDto);
        _mockRepository.Setup(x => x.AddAsync(user)).Returns(Task.CompletedTask);

        // Act
        var result = await _userService.CreateUserAsync(userDto);

        // Assert
        result.Should().BeEquivalentTo(createdUserDto);
        _mockMapper.Verify(x => x.Map<User>(userDto), Times.Once);
        _mockRepository.Verify(x => x.AddAsync(user), Times.Once);
        _mockMapper.Verify(x => x.Map<UserDto>(user), Times.Once);
    }
}
