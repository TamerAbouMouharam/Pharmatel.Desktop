using System;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;

namespace Pharmatel.Desktop.Dto;

public record class AuthResponse 
{
    [JsonPropertyName("token")]
    public string? Token { get; init; }

    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonPropertyName("role")]
    public string? Role { get; init; }

    [JsonPropertyName("patientId")]
    public int? PatientId { get; init; }
    
    [JsonPropertyName("pharmacyId")]
    public int? PharmacyId { get; init; }
}