namespace Pharmatel.Desktop.Dto;

public record class RegisterRequest
(
    string Username,
    string Password,
    string? Role,
    string? Name,
    string? Email,
    string? PhoneNumber,
    string? PharmacyName,
    string? PharmacistName,
    double? Lat,
    double? Lng
);
