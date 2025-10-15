using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.Interfaces;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        private readonly IMapper _mapper;
        public AuditLogController(IAuditLogService auditLogService, IMapper mapper)
        {
            _auditLogService = auditLogService;
            _mapper = mapper;
        }


        [HttpGet("{tableName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLogs(string tableName)
        {
            try
            {
                var logs = await _auditLogService.GetCleanLogsAsync(tableName);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
