using Microsoft.EntityFrameworkCore;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlinePharmacyPortal.Infrastructure.Repositories
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(PharmacyDbContext context) : base(context) { }

        public async Task<IEnumerable<AuditLog>> GetLogsByTableAsync(string tableName)
        {
            return await _context.Set<AuditLog>()
                .Where(a => a.TableName == tableName)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }

    }
}
