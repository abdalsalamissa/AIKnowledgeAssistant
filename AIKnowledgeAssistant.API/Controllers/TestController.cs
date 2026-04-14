using AIKnowledgeAssistant.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AIKnowledgeAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IEmbeddingService _embedding;

        public TestController(IEmbeddingService embedding)
        {
            _embedding = embedding;
        }

        [HttpGet]
        public async Task<IActionResult> Test()
        {
            var result = await _embedding.GenerateEmbeddingAsync("Hello world");
            return Ok(result.Length);
        }
    }
}
