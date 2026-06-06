using System;

namespace Pharmatel.Desktop.Dto;

public record class PrescriptionDto
(
    Guid Id,
    int PatientId,
    int MedicineId,
    string MedicineName,
    string Dose,
    string Frequency,
    DateTime StartDate,
    DateTime EndDate,
    DateTime IssuedAt,
    bool ByPharmacist,
    int PharmacyId,
    string? FoodRequirements
);
