using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IAuditLogService
    {
        /// <summary>
        /// Get all raw audit logs for a specific table/entity
        /// </summary>
        /// <param name="tableName">Name of the table/entity</param>
        /// <returns>List of AuditLogs</returns>
        Task<IEnumerable<AuditLog>> GetLogsAsync(string tableName);

        /// <summary>
        /// Get all audit logs in a cleaner, deserialized format
        /// </summary>
        /// <param name="tableName">Name of the table/entity</param>
        /// <returns>List of AuditLogReadDto</returns>
        Task<IEnumerable<AuditLogReadDto>> GetCleanLogsAsync(string tableName);

        /// <summary>
        /// Add a new audit log entry
        /// </summary>
        /// <param name="log">AuditLog entity to add</param>
        Task AddLogAsync(AuditLog log);
    }
}
