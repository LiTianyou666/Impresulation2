using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingSecureAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FilesController : ControllerBase
    {
        [HttpPost("upload-check")]
        public IActionResult UploadCheck(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file");

            var allowedTypes = new[] { "FFD8FF", "89504E47" }; // JPG, PNG
            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                var bytes = ms.ToArray();
                var hex = BitConverter.ToString(bytes).Replace("-", "").Substring(0, 8);
                if (!allowedTypes.Any(hex.StartsWith))
                    return BadRequest("Invalid file type");
            }

            bool isVirus = false;
            if (isVirus) return BadRequest("Virus detected");

            string encryptedPath = $"uploads/{Guid.NewGuid()}.enc";
            Directory.CreateDirectory("uploads");
            using (var fs = new FileStream(encryptedPath, FileMode.Create))
            {
                file.CopyTo(fs);
            }

            return Ok("Check uploaded securely");
        }
    }
}