using Microsoft.AspNetCore.Http;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class PrescriptionCreateDto
    {
        

        [Required]
        public string FileName { get; set; } = null!;

        [Required]
        [SwaggerSchema(Format = "binary")] // Shows file picker in Swagger
        public IFormFile FileContent { get; set; } = null!;

        public string? Notes { get; set; }
    }
}
