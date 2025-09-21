using BBVA.Health.Core.Entities;

namespace BBVA.Health.Core.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialization { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public DateTime ScheduledDateTime { get; set; }
    public int DurationMinutes { get; set; }
    public string? Notes { get; set; }
    public string? MeetingUrl { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateAppointmentDto
{
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public DateTime ScheduledDateTime { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public string? Notes { get; set; }
}

public class UpdateAppointmentDto
{
    public DateTime? ScheduledDateTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string? Notes { get; set; }
    public AppointmentStatus? Status { get; set; }
}
