namespace Pharmatel.Desktop.Dto;

public record class PatientDto
(
    int Id,
    string Name,
    string? Email,
    string? PhoneNumber
);
