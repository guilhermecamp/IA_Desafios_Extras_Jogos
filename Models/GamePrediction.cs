using Microsoft.ML.Data;

namespace ML_2025.Models
{
    public class GamePrediction
    {
        [ColumnName("PredictedLabel")]
        public string? PredictedGame { get; set; }

        public float[]? Score { get; set; }

        public float Confidence => Score?.Max() ?? 0f;
    }
}