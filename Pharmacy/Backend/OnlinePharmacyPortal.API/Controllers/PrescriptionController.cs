using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Services.Interfaces;
using System.Security.Claims;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All endpoints require login
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        // GET: api/Prescription
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrescriptionReadDto>>> GetAll()
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var prescriptions = await _prescriptionService.GetAllAsync();

            if (role == "Customer")
            {
                prescriptions = prescriptions.Where(p => p.UserId == userId);
            }

            return Ok(prescriptions);
        }

        // GET: api/Prescription/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrescriptionReadDto>> GetById(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var prescription = await _prescriptionService.GetByIdAsync(id);
            if (prescription == null)
                return NotFound(new { Message = "Prescription not found." });

            if (role == "Customer" && prescription.UserId != userId)
                return Forbid();

            return Ok(prescription);
        }

        // POST: api/Prescription/upload
        [HttpPost("upload")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<PrescriptionReadDto>> Upload([FromForm] PrescriptionCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var userEmail = User.FindFirst(ClaimTypes.Email)!.Value;

            var uploadedPrescription = await _prescriptionService.UploadAsync(dto, userId, userEmail);
            return CreatedAtAction(nameof(GetById), new { id = uploadedPrescription.Id }, uploadedPrescription);
        }

        // PATCH: api/Prescription/verify/5?isVerified=true
        [HttpPatch("verify/{id}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> Verify(int id, [FromQuery] bool isVerified, [FromBody] PrescriptionVerifyDto? dto)
        {
            var pharmacistId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var pharmacistName = User.FindFirst(ClaimTypes.Name)!.Value;
            var remarks = dto?.Remarks;

            var prescription = await _prescriptionService.VerifyAsync(id, isVerified, pharmacistId, pharmacistName, remarks);
            if (prescription == null)
                return NotFound(new { Message = "Prescription not found." });

            var statusMessage = isVerified
                ? "Prescription approved successfully."
                : "Prescription rejected successfully.";

            return Ok(new { Message = statusMessage, Prescription = prescription });
        }

        // DELETE: api/Prescription/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var prescription = await _prescriptionService.GetByIdAsync(id);
            if (prescription == null)
                return NotFound(new { Message = "Prescription not found." });

            if (role == "Customer" && prescription.UserId != userId)
                return Forbid();

            var result = await _prescriptionService.DeleteAsync(id);
            if (!result)
                return NotFound(new { Message = "Could not delete prescription." });

            return NoContent();
        }
       
        [HttpGet("download/{id}")]
        [Authorize(Roles = "Customer,Pharmacist,Admin")]
        public async Task<IActionResult> DownloadFileById(int id)
        {
            Console.WriteLine($"Download request for prescription ID: {id}");

            var prescription = await _prescriptionService.GetByIdAsync(id);
            if (prescription == null || string.IsNullOrEmpty(prescription.FileUrl))
            {
                Console.WriteLine($"Prescription not found or FileUrl is empty. Prescription: {prescription?.Id}, FileUrl: {prescription?.FileUrl}");
                return NotFound(new { message = "Prescription not found." });
            }

            Console.WriteLine($"Original FileUrl: {prescription.FileUrl}");

            var rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var fullPath = Path.Combine(rootPath, prescription.FileUrl.TrimStart('/'));

            Console.WriteLine($"Root path: {rootPath}");
            Console.WriteLine($"Full path: {fullPath}");
            Console.WriteLine($"File exists: {System.IO.File.Exists(fullPath)}");

            if (!System.IO.File.Exists(fullPath))
            {
                // Try without wwwroot
                var alternativePath = Path.Combine(Directory.GetCurrentDirectory(), prescription.FileUrl.TrimStart('/'));
                Console.WriteLine($"Trying alternative path: {alternativePath}");
                Console.WriteLine($"Alternative exists: {System.IO.File.Exists(alternativePath)}");

                if (System.IO.File.Exists(alternativePath))
                {
                    fullPath = alternativePath;
                }
                else
                {
                    return NotFound(new { message = "File not found on server.", triedPath = fullPath, alternativePath = alternativePath });
                }
            }

            var contentType = fullPath.EndsWith(".pdf") ? "application/pdf" : "image/jpeg";
            var fileName = Path.GetFileName(fullPath);

            Console.WriteLine($"Serving file: {fileName} with content type: {contentType}");

            var fileBytes = System.IO.File.ReadAllBytes(fullPath);
            return File(fileBytes, contentType, fileName);
        }

        [HttpGet("test/{id}")]
        public IActionResult Test(int id)
        {
            Console.WriteLine($"Test endpoint called with ID: {id}");
            return Ok(new { message = $"Test successful for ID: {id}", timestamp = DateTime.Now });
        }

    }
}
