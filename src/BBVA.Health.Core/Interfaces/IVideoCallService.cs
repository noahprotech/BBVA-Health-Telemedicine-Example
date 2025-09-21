namespace BBVA.Health.Core.Interfaces;

public interface IVideoCallService
{
    Task<string> CreateMeetingAsync(string doctorId, string patientId, DateTime scheduledTime);
    Task<string> JoinMeetingAsync(string meetingId, string userId);
    Task<bool> EndMeetingAsync(string meetingId);
    Task<bool> IsMeetingActiveAsync(string meetingId);
    Task<MeetingInfo?> GetMeetingInfoAsync(string meetingId);
}

public class MeetingInfo
{
    public string Id { get; set; } = string.Empty;
    public string DoctorId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public DateTime ScheduledTime { get; set; }
    public string MeetingUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
