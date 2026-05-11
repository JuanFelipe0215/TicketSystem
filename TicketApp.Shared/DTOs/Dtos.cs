namespace  TicketApp.Shared.DTOs;

public record LoginRequest (string Email, string Password);

public record LoginResponse(
    string Token,
    string UserName,
    string Role,
    DateTime Expires
);

