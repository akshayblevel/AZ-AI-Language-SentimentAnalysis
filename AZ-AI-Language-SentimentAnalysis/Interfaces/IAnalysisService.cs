using AZ_AI_Language_SentimentAnalysis.Models;

namespace AZ_AI_Language_SentimentAnalysis.Interfaces
{
    public interface IAnalysisService
    {
        Task<SentimentResponse> SentimentAnalysis(string data);
    }
}
