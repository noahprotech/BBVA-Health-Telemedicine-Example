using BBVA.Health.Core.DTOs;
using BBVA.Health.Core.Entities;
using BBVA.Health.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BBVA.Health.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFhirService _fhirService;
    private readonly IAuditService _auditService;
    private readonly ILogger<PrescriptionsController> _logger;

    public PrescriptionsController(
        IUnitOfWork unitOfWork,
        IFhirService fhirService,
        IAuditService auditService,
        ILogger<PrescriptionsController> logger)
    {
        _unitOfWork = unitOfWork;
        _fhirService = fhirService;
        _auditService = auditService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrescriptionDto>>> GetPrescriptions(
        [FromQuery] string? doctorId = null,
        [FromQuery] string? patientId = null,
        [FromQuery] int? appointmentId = null)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var prescriptions = await _unitOfWork.Prescriptions.FindAsync(p =>
                (string.IsNullOrEmpty(doctorId) || p.DoctorId == doctorId) &&
                (string.IsNullOrEmpty(patientId) || p.PatientId == patientId) &&
                (!appointmentId.HasValue || p.AppointmentId == appointmentId.Value));

            var prescriptionDtos = new List<PrescriptionDto>();
            foreach (var prescription in prescriptions)
            {
                var doctor = await _unitOfWork.Users.GetByIdAsync(prescription.DoctorId);
                var patient = await _unitOfWork.Users.GetByIdAsync(prescription.PatientId);

                prescriptionDtos.Add(new PrescriptionDto
                {
                    Id = prescription.Id,
                    DoctorId = prescription.DoctorId,
                    DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                    PatientId = prescription.PatientId,
                    PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                    AppointmentId = prescription.AppointmentId,
                    MedicationName = prescription.MedicationName,
                    Dosage = prescription.Dosage,
                    Instructions = prescription.Instructions,
                    Quantity = prescription.Quantity,
                    Refills = prescription.Refills,
                    PrescribedDate = prescription.PrescribedDate,
                    ExpiryDate = prescription.ExpiryDate,
                    Status = prescription.Status,
                    Notes = prescription.Notes,
                    FhirMedicationRequestId = prescription.FhirMedicationRequestId,
                    CreatedAt = prescription.CreatedAt,
                    UpdatedAt = prescription.UpdatedAt
                });
            }

            await _auditService.LogDataAccessAsync(currentUserId, "Prescription", "List", "Read");
            return Ok(prescriptionDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting prescriptions");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrescriptionDto>> GetPrescription(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var prescription = await _unitOfWork.Prescriptions.GetByIdAsync(id);
            if (prescription == null)
                return NotFound();

            var doctor = await _unitOfWork.Users.GetByIdAsync(prescription.DoctorId);
            var patient = await _unitOfWork.Users.GetByIdAsync(prescription.PatientId);

            var prescriptionDto = new PrescriptionDto
            {
                Id = prescription.Id,
                DoctorId = prescription.DoctorId,
                DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                PatientId = prescription.PatientId,
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                AppointmentId = prescription.AppointmentId,
                MedicationName = prescription.MedicationName,
                Dosage = prescription.Dosage,
                Instructions = prescription.Instructions,
                Quantity = prescription.Quantity,
                Refills = prescription.Refills,
                PrescribedDate = prescription.PrescribedDate,
                ExpiryDate = prescription.ExpiryDate,
                Status = prescription.Status,
                Notes = prescription.Notes,
                FhirMedicationRequestId = prescription.FhirMedicationRequestId,
                CreatedAt = prescription.CreatedAt,
                UpdatedAt = prescription.UpdatedAt
            };

            await _auditService.LogDataAccessAsync(currentUserId, "Prescription", id.ToString(), "Read");
            return Ok(prescriptionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting prescription {PrescriptionId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<PrescriptionDto>> CreatePrescription([FromBody] CreatePrescriptionDto createPrescriptionDto)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var prescription = new Prescription
            {
                DoctorId = createPrescriptionDto.DoctorId,
                PatientId = createPrescriptionDto.PatientId,
                AppointmentId = createPrescriptionDto.AppointmentId,
                MedicationName = createPrescriptionDto.MedicationName,
                Dosage = createPrescriptionDto.Dosage,
                Instructions = createPrescriptionDto.Instructions,
                Quantity = createPrescriptionDto.Quantity,
                Refills = createPrescriptionDto.Refills,
                PrescribedDate = DateTime.UtcNow,
                ExpiryDate = createPrescriptionDto.ExpiryDate,
                Status = PrescriptionStatus.Active,
                Notes = createPrescriptionDto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Prescriptions.AddAsync(prescription);
            await _unitOfWork.SaveChangesAsync();

            // Create FHIR MedicationRequest
            var fhirId = await _fhirService.CreateMedicationRequestAsync(prescription);
            if (!string.IsNullOrEmpty(fhirId))
            {
                prescription.FhirMedicationRequestId = fhirId;
                await _unitOfWork.UpdateAsync(prescription);
                await _unitOfWork.SaveChangesAsync();
            }

            await _auditService.LogActionAsync(currentUserId, "CreatePrescription", "Prescription", prescription.Id.ToString(), 
                $"Created prescription for {prescription.MedicationName}");

            var doctor = await _unitOfWork.Users.GetByIdAsync(prescription.DoctorId);
            var patient = await _unitOfWork.Users.GetByIdAsync(prescription.PatientId);

            var prescriptionDto = new PrescriptionDto
            {
                Id = prescription.Id,
                DoctorId = prescription.DoctorId,
                DoctorName = doctor != null ? $"{doctor.FirstName} {doctor.LastName}" : "Unknown",
                PatientId = prescription.PatientId,
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Unknown",
                AppointmentId = prescription.AppointmentId,
                MedicationName = prescription.MedicationName,
                Dosage = prescription.Dosage,
                Instructions = prescription.Instructions,
                Quantity = prescription.Quantity,
                Refills = prescription.Refills,
                PrescribedDate = prescription.PrescribedDate,
                ExpiryDate = prescription.ExpiryDate,
                Status = prescription.Status,
                Notes = prescription.Notes,
                FhirMedicationRequestId = prescription.FhirMedicationRequestId,
                CreatedAt = prescription.CreatedAt,
                UpdatedAt = prescription.UpdatedAt
            };

            return CreatedAtAction(nameof(GetPrescription), new { id = prescription.Id }, prescriptionDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating prescription");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePrescription(int id, [FromBody] UpdatePrescriptionDto updatePrescriptionDto)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var prescription = await _unitOfWork.Prescriptions.GetByIdAsync(id);
            if (prescription == null)
                return NotFound();

            if (updatePrescriptionDto.MedicationName != null)
                prescription.MedicationName = updatePrescriptionDto.MedicationName;

            if (updatePrescriptionDto.Dosage != null)
                prescription.Dosage = updatePrescriptionDto.Dosage;

            if (updatePrescriptionDto.Instructions != null)
                prescription.Instructions = updatePrescriptionDto.Instructions;

            if (updatePrescriptionDto.Quantity.HasValue)
                prescription.Quantity = updatePrescriptionDto.Quantity.Value;

            if (updatePrescriptionDto.Refills.HasValue)
                prescription.Refills = updatePrescriptionDto.Refills.Value;

            if (updatePrescriptionDto.ExpiryDate.HasValue)
                prescription.ExpiryDate = updatePrescriptionDto.ExpiryDate.Value;

            if (updatePrescriptionDto.Status.HasValue)
                prescription.Status = updatePrescriptionDto.Status.Value;

            if (updatePrescriptionDto.Notes != null)
                prescription.Notes = updatePrescriptionDto.Notes;

            prescription.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.UpdateAsync(prescription);
            await _unitOfWork.SaveChangesAsync();

            // Update FHIR MedicationRequest if it exists
            if (!string.IsNullOrEmpty(prescription.FhirMedicationRequestId))
            {
                await _fhirService.UpdateMedicationRequestAsync(prescription.FhirMedicationRequestId, prescription);
            }

            await _auditService.LogActionAsync(currentUserId, "UpdatePrescription", "Prescription", id.ToString(), 
                "Updated prescription details");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating prescription {PrescriptionId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePrescription(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var prescription = await _unitOfWork.Prescriptions.GetByIdAsync(id);
            if (prescription == null)
                return NotFound();

            // Delete FHIR MedicationRequest if it exists
            if (!string.IsNullOrEmpty(prescription.FhirMedicationRequestId))
            {
                await _fhirService.DeleteResourceAsync("MedicationRequest", prescription.FhirMedicationRequestId);
            }

            await _unitOfWork.DeleteAsync(prescription);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogActionAsync(currentUserId, "DeletePrescription", "Prescription", id.ToString(), 
                "Deleted prescription");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting prescription {PrescriptionId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
