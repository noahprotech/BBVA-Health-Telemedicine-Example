using BBVA.Health.Core.Entities;

namespace BBVA.Health.Core.Interfaces;

public interface IFhirService
{
    Task<string> CreatePatientAsync(User patient);
    Task<string> CreatePractitionerAsync(User doctor);
    Task<string> CreateMedicationRequestAsync(Prescription prescription);
    Task<string> CreateAppointmentAsync(Appointment appointment);
    Task<bool> UpdatePatientAsync(string fhirId, User patient);
    Task<bool> UpdatePractitionerAsync(string fhirId, User doctor);
    Task<bool> UpdateMedicationRequestAsync(string fhirId, Prescription prescription);
    Task<bool> UpdateAppointmentAsync(string fhirId, Appointment appointment);
    Task<bool> DeleteResourceAsync(string resourceType, string fhirId);
    Task<T?> GetResourceAsync<T>(string resourceType, string fhirId) where T : class;
    Task<IEnumerable<T>> SearchResourcesAsync<T>(string resourceType, Dictionary<string, string> searchParams) where T : class;
}
