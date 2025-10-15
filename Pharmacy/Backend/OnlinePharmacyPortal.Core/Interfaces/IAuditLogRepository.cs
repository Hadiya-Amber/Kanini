using OnlinePharmacyPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IAuditLogRepository : IGenericRepository<AuditLog>
    {
        /// <summary>
        /// Get all audit logs for a specific table/entity
        /// </summary>
        /// <param name="tableName">Name of the table/entity</param>
        /// <returns>List of AuditLogs ordered by CreatedDate descending</returns>
        Task<IEnumerable<AuditLog>> GetLogsByTableAsync(string tableName);

    }
}
