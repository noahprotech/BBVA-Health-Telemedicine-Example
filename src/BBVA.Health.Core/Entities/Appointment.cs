using System.ComponentModel.DataAnnotations;

namespace BBVA.Health.Core.Entities;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string DoctorId { get; set; } = string.Empty;

    [Required]
    public string PatientId { get; set; } = string.Empty;

    [Required]
    public DateTime ScheduledDateTime { get; set; }

    public int DurationMinutes { get; set; } = 30;

    [MaxLength(500)]
    public string? Notes { get; set; }

    [MaxLength(200)]
    public string? MeetingUrl { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User Doctor { get; set; } = null!;
    public virtual User Patient { get; set; } = null!;
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

public enum AppointmentStatus
{
    Scheduled = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
    NoShow = 4
}
