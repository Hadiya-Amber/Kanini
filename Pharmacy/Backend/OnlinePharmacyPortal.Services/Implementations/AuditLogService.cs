using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepo;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(IAuditLogRepository auditLogRepo, ILogger<AuditLogService> logger)
        {
            _auditLogRepo = auditLogRepo;
            _logger = logger;
        }

        /// <summary>
        /// Returns raw AuditLog entities
        /// </summary>
        public async Task<IEnumerable<AuditLog>> GetLogsAsync(string tableName)
        {
            _logger.LogInformation("Retrieving audit logs for table: {TableName}", tableName);
            return await _auditLogRepo.GetLogsByTableAsync(tableName);
        }

        /// <summary>
        /// Returns deserialized, cleaner logs
        /// </summary>
        public async Task<IEnumerable<AuditLogReadDto>> GetCleanLogsAsync(string tableName)
        {
            var logs = await _auditLogRepo.GetLogsByTableAsync(tableName);

            return logs.Select(log => new AuditLogReadDto
            {
                Id = log.Id,
                TableName = log.TableName,
                Action = log.Action,
                ChangedBy = log.ChangedBy,
                CreatedDate = log.CreatedDate,
                OldValues = string.IsNullOrWhiteSpace(log.OldValues)
                    ? null
                    : JsonSerializer.Serialize(
                        JsonSerializer.Deserialize<Dictionary<string, object?>>(log.OldValues)),
                NewValues = string.IsNullOrWhiteSpace(log.NewValues)
                    ? null
                    : JsonSerializer.Serialize(
                        JsonSerializer.Deserialize<Dictionary<string, object?>>(log.NewValues))
            });
        }

        /// <summary>
        /// Add a new audit log entry
        /// </summary>
        public async Task AddLogAsync(AuditLog log)
        {
            _logger.LogInformation("Adding audit log: Table {TableName}, Action {Action}, User {ChangedBy}", log.TableName, log.Action, log.ChangedBy);
            await _auditLogRepo.AddAsync(log);
        }
    }
}
