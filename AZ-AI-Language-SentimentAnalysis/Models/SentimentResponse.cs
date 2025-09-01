namespace AZ_AI_Language_SentimentAnalysis.Models
{
    public class SentimentResponse
    {
        public string Sentiment { get; set; } = "";
        public double Positive { get; set; }
        public double Neutral { get; set; }
        public double Negative { get; set; }
    }
}
