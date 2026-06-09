using FinCore.Application.DTOs.Auth;
using FinCore.Application.Exceptions;
using FinCore.Application.Interfaces;
using FinCore.Domain.Repositories;

namespace FinCore.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ValidationException("Usuario y contraseña son obligatorios.");
        }

        var user = await _userRepository.GetByUsernameAsync(dto.Username.Trim(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user.Username, user.Id);
        return new LoginResponseDto(token, user.Username, expiresAt);
    }
}
