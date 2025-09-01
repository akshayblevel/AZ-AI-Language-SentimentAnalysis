using AZ_AI_Language_SentimentAnalysis.Interfaces;
using AZ_AI_Language_SentimentAnalysis.Models;
using Microsoft.AspNetCore.Mvc;

namespace AZ_AI_Language_SentimentAnalysis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController(IAnalysisService analysisService) : ControllerBase
    {
        [HttpPost("Sentiment")]
        public async Task<IActionResult> SentimentAnalysis([FromBody] SentimentRequest sentimentRequest)
        {
            var result = await analysisService.SentimentAnalysis(sentimentRequest.Text);
            return Ok(result);
        }
    }
}
