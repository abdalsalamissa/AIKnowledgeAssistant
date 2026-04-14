using AIKnowledgeAssistant.Application.Services;
using AIKnowledgeAssistant.Infrastructure.AI;
using Microsoft.AspNetCore.Mvc;

namespace AIKnowledgeAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly DocumentIngestionService _ingestionService;

        public UploadController(DocumentIngestionService ingestionService)
        {
            _ingestionService = ingestionService;
        }

        [HttpPost]
        public async Task<IActionResult> Upload([FromBody] UploadRequest request)
        {
            await _ingestionService.IngestAsync(request.Title, request.Content);
            return Ok("Document processed.");
        }

        [HttpPost("file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Invalid file.");

            string content;

            if (file.ContentType == "application/pdf")
            {
                content = PdfTextExtractor.ExtractText(file.OpenReadStream());
            }
            else
            {
                using var reader = new StreamReader(file.OpenReadStream());
                content = await reader.ReadToEndAsync();
            }

            await _ingestionService.IngestAsync(file.FileName, content);

            return Ok("File processed.");
        }
    }
    public record UploadRequest(string Title, string Content);
}
