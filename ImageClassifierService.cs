using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    public class ImageData
    {
        public string ImagePath { get; set; }
        public string Label { get; set; }
    }

    public class ImagePrediction
    {
        public string PredictedLabel { get; set; }
        public float[] Score { get; set; }
    }

    public class PredictionResult
    {
        public string PredictedCategory { get; set; }
        public float Confidence { get; set; }
        public Dictionary<string, float> AllScores { get; set; }
    }

    public class ImageClassifierService
    {
        private readonly MLContext _mlContext;
        private ITransformer _trainedModel;
        private PredictionEngine<ImageData, ImagePrediction> _predictionEngine;
        private string[] _labels;
        private readonly string _modelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imageModel.zip");

        public bool IsModelLoaded => _predictionEngine != null;

        public ImageClassifierService()
        {
            _mlContext = new MLContext(seed: 1);
            if (File.Exists(_modelPath))
            {
                LoadModel();
            }
        }

        public void TrainAndSaveModel(string datasetFolder)
        {
            if (!Directory.Exists(datasetFolder))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

            var images = new List<ImageData>();
            var subDirs = Directory.GetDirectories(datasetFolder);

            if (subDirs.Length < 2)
                throw new InvalidOperationException("Eğitim için en az 2 kategori klasörü bulunmalıdır.");

            foreach (var dir in subDirs)
            {
                string label = new DirectoryInfo(dir).Name;
                var files = Directory.GetFiles(dir, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".png", StringComparison.OrdinalIgnoreCase));

                foreach (var file in files)
                {
                    images.Add(new ImageData { ImagePath = file, Label = label });
                }
            }

            if (images.Count < 4)
                throw new InvalidOperationException("Eğitim için yeterli görüntü bulunamadı.");

            IDataView dataView = _mlContext.Data.LoadFromEnumerable(images);
            var shuffledData = _mlContext.Data.ShuffleRows(dataView);

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                    inputColumnName: "Label",
                    outputColumnName: "LabelAsKey")
                .Append(_mlContext.Transforms.LoadRawImageBytes(
                    outputColumnName: "Image",
                    imageFolder: null,
                    inputColumnName: nameof(ImageData.ImagePath)))
                .Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(
                    new ImageClassificationTrainer.Options
                    {
                        FeatureColumnName = "Image",
                        LabelColumnName = "LabelAsKey",
                        Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                        Epoch = 20,
                        BatchSize = 10,
                        LearningRate = 0.01f,
                        MetricsCallback = null
                    }))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            _trainedModel = pipeline.Fit(shuffledData);
            _mlContext.Model.Save(_trainedModel, shuffledData.Schema, _modelPath);

            CreatePredictionEngine();
        }

        private void LoadModel()
        {
            _trainedModel = _mlContext.Model.Load(_modelPath, out _);
            CreatePredictionEngine();
        }

        private void CreatePredictionEngine()
        {
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(_trainedModel);

            var labelBuffer = new VBuffer<ReadOnlyMemory<char>>();
            _predictionEngine.OutputSchema["Score"].Annotations.GetValue("SlotNames", ref labelBuffer);
            _labels = labelBuffer.DenseValues().Select(l => l.ToString()).ToArray();
        }

        public PredictionResult Predict(string imagePath)
        {
            if (!IsModelLoaded)
                throw new InvalidOperationException("Model henüz eğitilmedi veya yüklenmedi.");

            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Seçilen görüntü dosyası bulunamadı.");

            var input = new ImageData { ImagePath = imagePath };
            var prediction = _predictionEngine.Predict(input);

            var allScores = new Dictionary<string, float>();
            if (_labels != null && _labels.Length == prediction.Score.Length)
            {
                for (int i = 0; i < _labels.Length; i++)
                {
                    allScores[_labels[i]] = prediction.Score[i] * 100f;
                }
            }

            float maxConfidence = prediction.Score.Max() * 100f;

            return new PredictionResult
            {
                PredictedCategory = prediction.PredictedLabel,
                Confidence = maxConfidence,
                AllScores = allScores.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value)
            };
        }
    }
}