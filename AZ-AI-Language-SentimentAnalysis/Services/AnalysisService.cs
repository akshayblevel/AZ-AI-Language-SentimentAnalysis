using AZ_AI_Language_SentimentAnalysis.Interfaces;
using AZ_AI_Language_SentimentAnalysis.Models;
using Azure.AI.TextAnalytics;

namespace AZ_AI_Language_SentimentAnalysis.Services
{
    public class AnalysisService(TextAnalyticsClient textAnalytics) : IAnalysisService
    {
        public async Task<SentimentResponse> SentimentAnalysis(string data)
        {
            var response = await textAnalytics.AnalyzeSentimentAsync(data);

            var docSentiment = response.Value;

            var result = new SentimentResponse
            {
                Sentiment = docSentiment.Sentiment.ToString(),
                Positive = docSentiment.ConfidenceScores.Positive,
                Neutral = docSentiment.ConfidenceScores.Neutral,
                Negative = docSentiment.ConfidenceScores.Negative
            };

            return result;
        }
    }
}
