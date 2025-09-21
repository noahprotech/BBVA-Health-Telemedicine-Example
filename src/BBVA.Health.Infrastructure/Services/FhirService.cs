using BBVA.Health.Core.Entities;
using BBVA.Health.Core.Interfaces;
using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace BBVA.Health.Infrastructure.Services;

public class FhirService : IFhirService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FhirService> _logger;
    private readonly string _fhirBaseUrl;

    public FhirService(HttpClient httpClient, IConfiguration configuration, ILogger<FhirService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _fhirBaseUrl = _configuration["FhirSettings:BaseUrl"] ?? throw new ArgumentNullException("FhirSettings:BaseUrl");
    }

    public async Task<string> CreatePatientAsync(User patient)
    {
        try
        {
            var fhirPatient = new Patient
            {
                Id = Guid.NewGuid().ToString(),
                Name = new List<HumanName>
                {
                    new HumanName
                    {
                        Family = patient.LastName,
                        Given = new List<string> { patient.FirstName }
                    }
                },
                Telecom = new List<ContactPoint>
                {
                    new ContactPoint
                    {
                        System = ContactPoint.ContactPointSystem.Email,
                        Value = patient.Email,
                        Use = ContactPoint.ContactPointUse.Home
                    }
                },
                Gender = AdministrativeGender.Unknown,
                BirthDate = DateTime.Now.AddYears(-30).ToString("yyyy-MM-dd"),
                Active = patient.IsActive
            };

            if (!string.IsNullOrEmpty(patient.PhoneNumber))
            {
                fhirPatient.Telecom.Add(new ContactPoint
                {
                    System = ContactPoint.ContactPointSystem.Phone,
                    Value = patient.PhoneNumber,
                    Use = ContactPoint.ContactPointUse.Home
                });
            }

            var json = JsonSerializer.Serialize(fhirPatient, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/fhir+json");
            var response = await _httpClient.PostAsync($"{_fhirBaseUrl}/Patient", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var createdPatient = JsonSerializer.Deserialize<Patient>(responseContent);
                return createdPatient?.Id ?? string.Empty;
            }

            _logger.LogError("Failed to create FHIR Patient: {StatusCode} - {Content}", 
                response.StatusCode, await response.Content.ReadAsStringAsync());
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating FHIR Patient for user {UserId}", patient.Id);
            return string.Empty;
        }
    }

    public async Task<string> CreatePractitionerAsync(User doctor)
    {
        try
        {
            var practitioner = new Practitioner
            {
                Id = Guid.NewGuid().ToString(),
                Name = new List<HumanName>
                {
                    new HumanName
                    {
                        Family = doctor.LastName,
                        Given = new List<string> { doctor.FirstName }
                    }
                },
                Telecom = new List<ContactPoint>
                {
                    new ContactPoint
                    {
                        System = ContactPoint.ContactPointSystem.Email,
                        Value = doctor.Email,
                        Use = ContactPoint.ContactPointUse.Work
                    }
                },
                Gender = AdministrativeGender.Unknown,
                Active = doctor.IsActive
            };

            if (!string.IsNullOrEmpty(doctor.PhoneNumber))
            {
                practitioner.Telecom.Add(new ContactPoint
                {
                    System = ContactPoint.ContactPointSystem.Phone,
                    Value = doctor.PhoneNumber,
                    Use = ContactPoint.ContactPointUse.Work
                });
            }

            if (!string.IsNullOrEmpty(doctor.LicenseNumber))
            {
                practitioner.Qualification = new List<Practitioner.QualificationComponent>
                {
                    new Practitioner.QualificationComponent
                    {
                        Identifier = new List<Identifier>
                        {
                            new Identifier
                            {
                                System = "http://hl7.org/fhir/sid/us-npi",
                                Value = doctor.LicenseNumber
                            }
                        }
                    }
                };
            }

            var json = JsonSerializer.Serialize(practitioner, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/fhir+json");
            var response = await _httpClient.PostAsync($"{_fhirBaseUrl}/Practitioner", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var createdPractitioner = JsonSerializer.Deserialize<Practitioner>(responseContent);
                return createdPractitioner?.Id ?? string.Empty;
            }

            _logger.LogError("Failed to create FHIR Practitioner: {StatusCode} - {Content}", 
                response.StatusCode, await response.Content.ReadAsStringAsync());
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating FHIR Practitioner for user {UserId}", doctor.Id);
            return string.Empty;
        }
    }

    public async Task<string> CreateMedicationRequestAsync(Prescription prescription)
    {
        try
        {
            var medicationRequest = new MedicationRequest
            {
                Id = Guid.NewGuid().ToString(),
                Status = MedicationRequest.medicationrequestStatus.Active,
                Intent = MedicationRequest.medicationrequestIntent.Order,
                Medication = new CodeableConcept
                {
                    Text = prescription.MedicationName
                },
                Subject = new ResourceReference($"Patient/{prescription.PatientId}"),
                Requester = new ResourceReference($"Practitioner/{prescription.DoctorId}"),
                DosageInstruction = new List<MedicationRequest.DosageInstructionComponent>
                {
                    new MedicationRequest.DosageInstructionComponent
                    {
                        Text = prescription.Instructions,
                        DoseAndRate = new List<MedicationRequest.DosageInstructionDoseAndRateComponent>
                        {
                            new MedicationRequest.DosageInstructionDoseAndRateComponent
                            {
                                Dose = new SimpleQuantity
                                {
                                    Value = 1,
                                    Unit = prescription.Dosage
                                }
                            }
                        }
                    }
                },
                DispenseRequest = new MedicationRequest.DispenseRequestComponent
                {
                    Quantity = new SimpleQuantity
                    {
                        Value = prescription.Quantity
                    },
                    NumberOfRepeatsAllowed = prescription.Refills
                },
                AuthoredOn = prescription.PrescribedDate
            };

            var json = JsonSerializer.Serialize(medicationRequest, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/fhir+json");
            var response = await _httpClient.PostAsync($"{_fhirBaseUrl}/MedicationRequest", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var createdRequest = JsonSerializer.Deserialize<MedicationRequest>(responseContent);
                return createdRequest?.Id ?? string.Empty;
            }

            _logger.LogError("Failed to create FHIR MedicationRequest: {StatusCode} - {Content}", 
                response.StatusCode, await response.Content.ReadAsStringAsync());
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating FHIR MedicationRequest for prescription {PrescriptionId}", prescription.Id);
            return string.Empty;
        }
    }

    public async Task<string> CreateAppointmentAsync(Appointment appointment)
    {
        try
        {
            var fhirAppointment = new Hl7.Fhir.Model.Appointment
            {
                Id = Guid.NewGuid().ToString(),
                Status = Appointment.AppointmentStatus.Booked,
                ServiceCategory = new List<CodeableConcept>
                {
                    new CodeableConcept
                    {
                        Text = "Telemedicine Consultation"
                    }
                },
                Start = appointment.ScheduledDateTime,
                End = appointment.ScheduledDateTime.AddMinutes(appointment.DurationMinutes),
                Participant = new List<Hl7.Fhir.Model.Appointment.ParticipantComponent>
                {
                    new Hl7.Fhir.Model.Appointment.ParticipantComponent
                    {
                        Actor = new ResourceReference($"Practitioner/{appointment.DoctorId}"),
                        Required = Hl7.Fhir.Model.Appointment.ParticipantRequired.Required,
                        Status = Hl7.Fhir.Model.Appointment.ParticipantStatus.Accepted
                    },
                    new Hl7.Fhir.Model.Appointment.ParticipantComponent
                    {
                        Actor = new ResourceReference($"Patient/{appointment.PatientId}"),
                        Required = Hl7.Fhir.Model.Appointment.ParticipantRequired.Required,
                        Status = Hl7.Fhir.Model.Appointment.ParticipantStatus.Accepted
                    }
                }
            };

            if (!string.IsNullOrEmpty(appointment.Notes))
            {
                fhirAppointment.Comment = appointment.Notes;
            }

            var json = JsonSerializer.Serialize(fhirAppointment, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/fhir+json");
            var response = await _httpClient.PostAsync($"{_fhirBaseUrl}/Appointment", content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var createdAppointment = JsonSerializer.Deserialize<Hl7.Fhir.Model.Appointment>(responseContent);
                return createdAppointment?.Id ?? string.Empty;
            }

            _logger.LogError("Failed to create FHIR Appointment: {StatusCode} - {Content}", 
                response.StatusCode, await response.Content.ReadAsStringAsync());
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating FHIR Appointment for appointment {AppointmentId}", appointment.Id);
            return string.Empty;
        }
    }

    public async Task<bool> UpdatePatientAsync(string fhirId, User patient)
    {
        // Implementation for updating FHIR Patient
        return await Task.FromResult(true);
    }

    public async Task<bool> UpdatePractitionerAsync(string fhirId, User doctor)
    {
        // Implementation for updating FHIR Practitioner
        return await Task.FromResult(true);
    }

    public async Task<bool> UpdateMedicationRequestAsync(string fhirId, Prescription prescription)
    {
        // Implementation for updating FHIR MedicationRequest
        return await Task.FromResult(true);
    }

    public async Task<bool> UpdateAppointmentAsync(string fhirId, Appointment appointment)
    {
        // Implementation for updating FHIR Appointment
        return await Task.FromResult(true);
    }

    public async Task<bool> DeleteResourceAsync(string resourceType, string fhirId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{_fhirBaseUrl}/{resourceType}/{fhirId}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting FHIR resource {ResourceType}/{FhirId}", resourceType, fhirId);
            return false;
        }
    }

    public async Task<T?> GetResourceAsync<T>(string resourceType, string fhirId) where T : class
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_fhirBaseUrl}/{resourceType}/{fhirId}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting FHIR resource {ResourceType}/{FhirId}", resourceType, fhirId);
            return null;
        }
    }

    public async Task<IEnumerable<T>> SearchResourcesAsync<T>(string resourceType, Dictionary<string, string> searchParams) where T : class
    {
        try
        {
            var queryString = string.Join("&", searchParams.Select(kvp => $"{kvp.Key}={kvp.Value}"));
            var response = await _httpClient.GetAsync($"{_fhirBaseUrl}/{resourceType}?{queryString}");
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var bundle = JsonSerializer.Deserialize<Bundle>(content, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                return bundle?.Entry?.Select(e => e.Resource as T).Where(r => r != null).Cast<T>() ?? new List<T>();
            }
            return new List<T>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching FHIR resources {ResourceType}", resourceType);
            return new List<T>();
        }
    }
}
