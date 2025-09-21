using BBVA.Health.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace BBVA.Health.Infrastructure.Services;

public class VideoCallService : IVideoCallService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<VideoCallService> _logger;
    private readonly string _jitsiApiUrl;
    private readonly string _jitsiAppId;
    private readonly string _jitsiSecret;

    public VideoCallService(HttpClient httpClient, IConfiguration configuration, ILogger<VideoCallService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _jitsiApiUrl = _configuration["VideoCallSettings:JitsiApiUrl"] ?? throw new ArgumentNullException("VideoCallSettings:JitsiApiUrl");
        _jitsiAppId = _configuration["VideoCallSettings:JitsiAppId"] ?? throw new ArgumentNullException("VideoCallSettings:JitsiAppId");
        _jitsiSecret = _configuration["VideoCallSettings:JitsiSecret"] ?? throw new ArgumentNullException("VideoCallSettings:JitsiSecret");
    }

    public async Task<string> CreateMeetingAsync(string doctorId, string patientId, DateTime scheduledTime)
    {
        try
        {
            var meetingId = $"bbva-health-{Guid.NewGuid():N}";
            var meetingUrl = $"{_jitsiApiUrl}/{meetingId}";

            var meetingInfo = new MeetingInfo
            {
                Id = meetingId,
                DoctorId = doctorId,
                PatientId = patientId,
                ScheduledTime = scheduledTime,
                MeetingUrl = meetingUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // In a real implementation, you would store this in a database
            // For now, we'll just return the meeting URL
            _logger.LogInformation("Created meeting {MeetingId} for doctor {DoctorId} and patient {PatientId}", 
                meetingId, doctorId, patientId);

            return meetingUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating meeting for doctor {DoctorId} and patient {PatientId}", doctorId, patientId);
            return string.Empty;
        }
    }

    public async Task<string> JoinMeetingAsync(string meetingId, string userId)
    {
        try
        {
            // Generate JWT token for Jitsi authentication
            var token = GenerateJitsiToken(meetingId, userId);
            var meetingUrl = $"{_jitsiApiUrl}/{meetingId}?jwt={token}";

            _logger.LogInformation("User {UserId} joining meeting {MeetingId}", userId, meetingId);
            return meetingUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error joining meeting {MeetingId} for user {UserId}", meetingId, userId);
            return string.Empty;
        }
    }

    public async Task<bool> EndMeetingAsync(string meetingId)
    {
        try
        {
            // In a real implementation, you would call Jitsi API to end the meeting
            _logger.LogInformation("Ending meeting {MeetingId}", meetingId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ending meeting {MeetingId}", meetingId);
            return false;
        }
    }

    public async Task<bool> IsMeetingActiveAsync(string meetingId)
    {
        try
        {
            // In a real implementation, you would check with Jitsi API
            // For now, we'll assume meetings are active for 2 hours after creation
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if meeting {MeetingId} is active", meetingId);
            return false;
        }
    }

    public async Task<MeetingInfo?> GetMeetingInfoAsync(string meetingId)
    {
        try
        {
            // In a real implementation, you would retrieve from database
            return new MeetingInfo
            {
                Id = meetingId,
                DoctorId = string.Empty,
                PatientId = string.Empty,
                ScheduledTime = DateTime.UtcNow,
                MeetingUrl = $"{_jitsiApiUrl}/{meetingId}",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting meeting info for {MeetingId}", meetingId);
            return null;
        }
    }

    private string GenerateJitsiToken(string meetingId, string userId)
    {
        // In a real implementation, you would generate a proper JWT token
        // This is a simplified version for demonstration
        var payload = new
        {
            iss = _jitsiAppId,
            aud = "jitsi",
            exp = DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds(),
            nbf = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            room = meetingId,
            sub = _jitsiApiUrl,
            context = new
            {
                user = new
                {
                    id = userId,
                    name = $"User {userId}",
                    moderator = false
                }
            }
        };

        // In a real implementation, you would sign this with the secret
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload)));
    }
}
