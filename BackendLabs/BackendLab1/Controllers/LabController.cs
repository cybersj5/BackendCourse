using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using System.Security.Cryptography;

namespace BackendLab1.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LabController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public LabController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        [HttpGet]
        public async Task<IActionResult> QueryFormat([FromQuery] string format)
        {
            var data = new
            {
                message = "Привет!",
                timestamp = DateTime.UtcNow,
            };

            if (format?.ToLower() == "html")
            {
                var htmlContent = $@"<!DOCTYPE html>
                    <html>
                    <head><title>Data</title></head>
                    <body>
                        <h1>{data.message}</h1>
                        <p>Timestamp: {data.timestamp:yyyy-MM-dd HH:mm:ss UTC}</p>
                    </body>
                    </html>";
                return Content(htmlContent, "text/html; charset=utf-8");
            }
            if (format?.ToLower() == "json")
            {
                return Ok(data);
            }
            return BadRequest("Неверный формат!");
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("Файл не указан");
            }

            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Недопустимый формат!");
            }

            var fileName = file.FileName;

            var uploadFolder = Path.Combine(_environment.WebRootPath, "images");

            var filePath = Path.Combine(uploadFolder, fileName.ToString());

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var imageUrl = $"/images/{fileName}";

            return Ok(new { url = imageUrl });
        }
    }
}
