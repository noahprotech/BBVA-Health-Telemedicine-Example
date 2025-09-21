using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BBVA.Health.Core.Entities;

public class User : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? LicenseNumber { get; set; }

    [MaxLength(100)]
    public string? Specialization { get; set; }

    public UserType UserType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<Appointment> DoctorAppointments { get; set; } = new List<Appointment>();
    public virtual ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

public enum UserType
{
    Patient = 0,
    Doctor = 1,
    Admin = 2
}
