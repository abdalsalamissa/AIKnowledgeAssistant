using AIKnowledgeAssistant.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIKnowledgeAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AskController : ControllerBase
    {
        private readonly RagService _ragService;

        public AskController(RagService ragService)
        {
            _ragService = ragService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] string question)
        {
            var response = await _ragService.AskAsync(question);
            return Ok(response);
        }
    }
}
