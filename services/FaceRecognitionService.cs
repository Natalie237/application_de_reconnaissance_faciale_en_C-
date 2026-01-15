using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace FaceDetector3._0.controllers
{
    public class FaceRecognitionService
    {
        private readonly CascadeClassifier _faceCascade;
        private LBPHFaceRecognizer _recognizer;

        public FaceRecognitionService(string cascadeFilePath)
        {
            if (!File.Exists(cascadeFilePath))
                throw new FileNotFoundException("Cascade file not found.", cascadeFilePath);

            _faceCascade = new CascadeClassifier(cascadeFilePath);
            _recognizer = new LBPHFaceRecognizer(); // initialisé vide
        }

        // Entraîne le modèle à partir d'une collection d'images de visage et d'étiquettes entières
        public void Train(List<Mat> faceImages, int[] labels)
        {
            if (faceImages == null || faceImages.Count == 0)
                throw new ArgumentException("Aucune image fournie pour l'entraînement.", nameof(faceImages));
            if (labels == null || labels.Length != faceImages.Count)
                throw new ArgumentException("Labels manquants ou taille incorrecte.", nameof(labels));

            // Normaliser : toutes les images doivent être de même taille et en niveaux de gris
            var prepared = faceImages.Select(m =>
            {
                var gray = new Mat();
                CvInvoke.CvtColor(m, gray, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
                var resized = new Mat();
                CvInvoke.Resize(gray, resized, new Size(100, 100));
                return resized;
            }).ToArray();

            _recognizer = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
            _recognizer.Train(prepared, labels);
        }

        // Sauvegarde et chargement du modèle
        public void SaveModel(string filePath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? "");
            _recognizer.Write(filePath);
        }

        public void LoadModel(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Model file not found.", filePath);

            _recognizer = new LBPHFaceRecognizer();
            _recognizer.Read(filePath);
        }

        // Reconnaît les visages dans une image/frame et retourne (label, distance, rectangle)
        public List<(int Label, double Distance, Rectangle Rect)> Recognize(Mat frame)
        {
            var results = new List<(int, double, Rectangle)>();
            if (frame == null) return results;

            var gray = new Mat();
            CvInvoke.CvtColor(frame, gray, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);

            var faces = _faceCascade.DetectMultiScale(gray, 1.1, 4, Size.Empty);
            foreach (var r in faces)
            {
                using var faceMat = new Mat(gray, r);
                var resized = new Mat();
                CvInvoke.Resize(faceMat, resized, new Size(100, 100));

                var prediction = _recognizer.Predict(resized);
                results.Add((prediction.Label, prediction.Distance, r));
            }

            return results;
        }
    }
}