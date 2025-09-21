using BBVA.Health.Core.DTOs;
using BBVA.Health.Core.Entities;
using BBVA.Health.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BBVA.Health.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IVideoCallService _videoCallService;
    private readonly IAuditService _auditService;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(
        IUnitOfWork unitOfWork,
        IVideoCallService videoCallService,
        IAuditService auditService,
        ILogger<AppointmentsController> logger)
    {
        _unitOfWork = unitOfWork;
        _videoCallService = videoCallService;
        _auditService = auditService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments(
        [FromQuery] string? doctorId = null,
        [FromQuery] string? patientId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointments = await _unitOfWork.Appointments.FindAsync(a =>
                (string.IsNullOrEmpty(doctorId) || a.DoctorId == doctorId) &&
                (string.IsNullOrEmpty(patientId) || a.PatientId == patientId) &&
                (!fromDate.HasValue || a.ScheduledDateTime >= fromDate.Value) &&
                (!toDate.HasValue || a.ScheduledDateTime <= toDate.Value));

            var appointmentDtos = new List<AppointmentDto>();
            foreach (var appointment in appointments)
            {
                var doctor = await _unitOfWork.Users.GetByIdAsync(appointment.DoctorId);
                var patient = await _unitOfWork.Users.GetByIdAsync(appointment.PatientId);

                appointmentDtos.Add(new AppointmentDto
                {
                    Id = appointment.Id,
                    DoctorId = appointment.DoctorId,
                    DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                    DoctorSpecialization = doctor?.Specialization ?? "",
                    PatientId = appointment.PatientId,
                    PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                    ScheduledDateTime = appointment.ScheduledDateTime,
                    DurationMinutes = appointment.DurationMinutes,
                    Notes = appointment.Notes,
                    MeetingUrl = appointment.MeetingUrl,
                    Status = appointment.Status,
                    CreatedAt = appointment.CreatedAt,
                    UpdatedAt = appointment.UpdatedAt
                });
            }

            await _auditService.LogDataAccessAsync(currentUserId, "Appointment", "List", "Read");
            return Ok(appointmentDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting appointments");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointment(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return NotFound();

            var doctor = await _unitOfWork.Users.GetByIdAsync(appointment.DoctorId);
            var patient = await _unitOfWork.Users.GetByIdAsync(appointment.PatientId);

            var appointmentDto = new AppointmentDto
            {
                Id = appointment.Id,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                DoctorSpecialization = doctor?.Specialization ?? "",
                PatientId = appointment.PatientId,
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                ScheduledDateTime = appointment.ScheduledDateTime,
                DurationMinutes = appointment.DurationMinutes,
                Notes = appointment.Notes,
                MeetingUrl = appointment.MeetingUrl,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt,
                UpdatedAt = appointment.UpdatedAt
            };

            await _auditService.LogDataAccessAsync(currentUserId, "Appointment", id.ToString(), "Read");
            return Ok(appointmentDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting appointment {AppointmentId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment([FromBody] CreateAppointmentDto createAppointmentDto)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointment = new Appointment
            {
                DoctorId = createAppointmentDto.DoctorId,
                PatientId = createAppointmentDto.PatientId,
                ScheduledDateTime = createAppointmentDto.ScheduledDateTime,
                DurationMinutes = createAppointmentDto.DurationMinutes,
                Notes = createAppointmentDto.Notes,
                Status = AppointmentStatus.Scheduled,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Appointments.AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            // Create video meeting
            var meetingUrl = await _videoCallService.CreateMeetingAsync(
                appointment.DoctorId, 
                appointment.PatientId, 
                appointment.ScheduledDateTime);

            appointment.MeetingUrl = meetingUrl;
            await _unitOfWork.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogActionAsync(currentUserId, "CreateAppointment", "Appointment", appointment.Id.ToString(), 
                $"Created appointment for {appointment.ScheduledDateTime}");

            var doctor = await _unitOfWork.Users.GetByIdAsync(appointment.DoctorId);
            var patient = await _unitOfWork.Users.GetByIdAsync(appointment.PatientId);

            var appointmentDto = new AppointmentDto
            {
                Id = appointment.Id,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                DoctorSpecialization = doctor?.Specialization ?? "",
                PatientId = appointment.PatientId,
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                ScheduledDateTime = appointment.ScheduledDateTime,
                DurationMinutes = appointment.DurationMinutes,
                Notes = appointment.Notes,
                MeetingUrl = appointment.MeetingUrl,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt,
                UpdatedAt = appointment.UpdatedAt
            };

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointmentDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating appointment");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAppointment(int id, [FromBody] UpdateAppointmentDto updateAppointmentDto)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return NotFound();

            if (updateAppointmentDto.ScheduledDateTime.HasValue)
                appointment.ScheduledDateTime = updateAppointmentDto.ScheduledDateTime.Value;

            if (updateAppointmentDto.DurationMinutes.HasValue)
                appointment.DurationMinutes = updateAppointmentDto.DurationMinutes.Value;

            if (updateAppointmentDto.Notes != null)
                appointment.Notes = updateAppointmentDto.Notes;

            if (updateAppointmentDto.Status.HasValue)
                appointment.Status = updateAppointmentDto.Status.Value;

            appointment.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogActionAsync(currentUserId, "UpdateAppointment", "Appointment", id.ToString(), 
                "Updated appointment details");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating appointment {AppointmentId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return NotFound();

            await _unitOfWork.DeleteAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogActionAsync(currentUserId, "DeleteAppointment", "Appointment", id.ToString(), 
                "Deleted appointment");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting appointment {AppointmentId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost("{id}/join")]
    public async Task<ActionResult<string>> JoinAppointment(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Scheduled && appointment.Status != AppointmentStatus.InProgress)
                return BadRequest("Appointment is not available for joining");

            var meetingUrl = await _videoCallService.JoinMeetingAsync(
                appointment.MeetingUrl?.Split('/').Last() ?? "", 
                currentUserId);

            if (appointment.Status == AppointmentStatus.Scheduled)
            {
                appointment.Status = AppointmentStatus.InProgress;
                await _unitOfWork.UpdateAsync(appointment);
                await _unitOfWork.SaveChangesAsync();
            }

            await _auditService.LogActionAsync(currentUserId, "JoinAppointment", "Appointment", id.ToString(), 
                "Joined appointment meeting");

            return Ok(new { MeetingUrl = meetingUrl });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error joining appointment {AppointmentId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
