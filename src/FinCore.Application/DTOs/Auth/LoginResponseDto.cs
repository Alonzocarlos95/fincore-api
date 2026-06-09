namespace FinCore.Application.DTOs.Auth;

public record LoginResponseDto(string Token, string Username, DateTime ExpiresAt);
