using BBVA.Health.Core.Entities;

namespace BBVA.Health.Core.DTOs;

public class PrescriptionDto
{
    public int Id { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public string MedicationName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Refills { get; set; }
    public DateTime PrescribedDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public PrescriptionStatus Status { get; set; }
    public string? Notes { get; set; }
    public string? FhirMedicationRequestId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreatePrescriptionDto
{
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public string MedicationName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Refills { get; set; } = 0;
    public DateTime? ExpiryDate { get; set; }
    public string? Notes { get; set; }
}

public class UpdatePrescriptionDto
{
    public string? MedicationName { get; set; }
    public string? Dosage { get; set; }
    public string? Instructions { get; set; }
    public int? Quantity { get; set; }
    public int? Refills { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public PrescriptionStatus? Status { get; set; }
    public string? Notes { get; set; }
}
