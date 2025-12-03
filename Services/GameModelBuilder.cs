using Microsoft.ML;
using Microsoft.ML.Data;
using ML_2025.Models;

namespace ML_2025.Services
{
    public static class GameModelBuilder
    {
        private static MLContext? _mlContext;
        private static PredictionEngine<GameDetectionData, GamePrediction>? _predictionEngine;
        
    private static readonly string DataPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels", "dataset_jogos.csv");
        private static readonly string ModelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels", "trained_model.zip");

        public static bool IsModelReady => _predictionEngine != null;

        public static void InitializeModel()
        {
            _mlContext = new MLContext(seed: 0);
            
            try
            {
                ITransformer model;
                
                if (File.Exists(ModelPath))
                {
                    model = _mlContext.Model.Load(ModelPath, out var modelInputSchema);
                }
                else if (File.Exists(DataPath))
                {
                    model = BuildAndTrainModel(_mlContext, DataPath);
                    var dataView = _mlContext.Data.LoadFromTextFile<GameDetectionData>(DataPath, hasHeader: true, separatorChar: ',');
                    _mlContext.Model.Save(model, dataView.Schema, ModelPath);
                }
                else
                {
                    return;
                }
                
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<GameDetectionData, GamePrediction>(model);
            }
            catch
            {
            }
        }

        public static ITransformer BuildAndTrainModel(MLContext mlContext, string dataPath)
        {
            var dataView = mlContext.Data.LoadFromTextFile<GameDetectionData>(dataPath, hasHeader: true, separatorChar: ',');

            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label", "GameLabel")
                .Append(mlContext.Transforms.Text.FeaturizeText("Features", "UserInput"))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel", "Label"));

            return pipeline.Fit(dataView);
        }

        public static GamePrediction? PredictGame(string userInput)
        {
            if (_predictionEngine == null) return null;

            try
            {
                var input = new GameDetectionData { UserInput = userInput };
                return _predictionEngine.Predict(input);
            }
            catch
            {
                return null;
            }
        }
    }
}