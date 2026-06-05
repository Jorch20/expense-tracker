using ExpenseTracker.Application.Authentication;
using ExpenseTracker.Application.DTOs.Auth;
using ExpenseTracker.Application.Repositories;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Domain.Entities;
using FluentAssertions;

using Moq;
using Xunit;

namespace ExpenseTracker.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository;
    private readonly Mock<IPasswordHasher> _passwordHasher;
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGenerator;

    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _userRepository = new Mock<IUserRepository>();
        _passwordHasher = new Mock<IPasswordHasher>();
        _jwtTokenGenerator = new Mock<IJwtTokenGenerator>();

        _service = new AuthService(
            _userRepository.Object,
            _passwordHasher.Object,
            _jwtTokenGenerator.Object);
    }

    [Fact]
    public async Task Register_WhenUserDoesNotExist_ShouldCreateUser()
    {
        var request = new RegisterRequest
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _passwordHasher
            .Setup(x => x.Hash(request.Password))
            .Returns("hashed-password");

        await _service.RegisterAsync(request);

        _userRepository.Verify(
            x => x.CreateAsync(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task Register_WhenUserAlreadyExists_ShouldThrow()
    {
        var request = new RegisterRequest
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(new User());

        var action = async () =>
            await _service.RegisterAsync(request);

        await action
            .Should()
            .ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task Login_WhenCredentialsAreValid_ShouldReturnToken()
    {
        var request = new LoginRequest
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = "hashed-password"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.Verify(
                request.Password,
                user.PasswordHash))
            .Returns(true);

        _jwtTokenGenerator
            .Setup(x => x.GenerateToken(
                user.Id,
                user.Email))
            .Returns("jwt-token");

        var result =
            await _service.LoginAsync(request);

        result.Token.Should().Be("jwt-token");
    }

    [Fact]
    public async Task Login_WhenPasswordIsInvalid_ShouldThrow()
    {
        var request = new LoginRequest
        {
            Email = "test@test.com",
            Password = "WrongPassword"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = "hashed-password"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.Verify(
                request.Password,
                user.PasswordHash))
            .Returns(false);

        var action = async () =>
            await _service.LoginAsync(request);

        await action
            .Should()
            .ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Login_WhenUserDoesNotExist_ShouldThrow()
    {
        var request = new LoginRequest
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        var action = async () =>
            await _service.LoginAsync(request);

        await action
            .Should()
            .ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Register_WhenEmailIsEmpty_ShouldThrow()
    {
        var request = new RegisterRequest
        {
            Email = string.Empty,
            Password = "Password123!"
        };

        var action = async () =>
            await _service.RegisterAsync(request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Register_WhenPasswordIsEmpty_ShouldThrow()
    {
        var request = new RegisterRequest
        {
            Email = "test@test.com",
            Password = string.Empty
        };

        var action = async () =>
            await _service.RegisterAsync(request);

        await action
            .Should()
            .ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Login_WhenCredentialsAreValid_ShouldGenerateToken()
    {
        var request = new LoginRequest
        {
            Email = "test@test.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = "hash"
        };

        _userRepository
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.Verify(
                request.Password,
                user.PasswordHash))
            .Returns(true);

        _jwtTokenGenerator
            .Setup(x => x.GenerateToken(
                user.Id,
                user.Email))
            .Returns("token");

        await _service.LoginAsync(request);

        _jwtTokenGenerator.Verify(
            x => x.GenerateToken(
                user.Id,
                user.Email),
            Times.Once);
    }
}