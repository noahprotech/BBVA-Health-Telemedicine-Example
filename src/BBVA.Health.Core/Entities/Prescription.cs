using System.ComponentModel.DataAnnotations;

namespace BBVA.Health.Core.Entities;

public class Prescription
{
    public int Id { get; set; }

    [Required]
    public string DoctorId { get; set; } = string.Empty;

    [Required]
    public string PatientId { get; set; } = string.Empty;

    public int? AppointmentId { get; set; }

    [Required]
    [MaxLength(200)]
    public string MedicationName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Dosage { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Instructions { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int Refills { get; set; } = 0;

    public DateTime PrescribedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ExpiryDate { get; set; }

    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Active;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    // FHIR MedicationRequest ID for integration
    [MaxLength(100)]
    public string? FhirMedicationRequestId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User Doctor { get; set; } = null!;
    public virtual User Patient { get; set; } = null!;
    public virtual Appointment? Appointment { get; set; }
}

public enum PrescriptionStatus
{
    Active = 0,
    Filled = 1,
    Cancelled = 2,
    Expired = 3
}
