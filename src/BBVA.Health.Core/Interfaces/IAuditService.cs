namespace BBVA.Health.Core.Interfaces;

public interface IAuditService
{
    Task LogActionAsync(string userId, string action, string entityType, string? entityId = null, string? details = null);
    Task LogDataAccessAsync(string userId, string entityType, string entityId, string action);
    Task LogSecurityEventAsync(string userId, string eventType, string details);
    Task<IEnumerable<AuditLog>> GetAuditLogsAsync(string userId, DateTime? fromDate = null, DateTime? toDate = null);
    Task<IEnumerable<AuditLog>> GetDataAccessLogsAsync(string entityType, string entityId);
}
