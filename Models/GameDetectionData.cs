using Microsoft.ML.Data;

namespace ML_2025.Models
{
    public class GameDetectionData
    {
        [LoadColumn(0)]
        public string? UserInput { get; set; }

        [LoadColumn(1)]
        public string? GameLabel { get; set; }
    }
}