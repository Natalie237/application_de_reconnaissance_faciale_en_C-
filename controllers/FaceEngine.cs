using Emgu.CV;
using Emgu.CV.Face;
using FaceDetector3._0.controllers;

namespace FaceDetector3._0.engine
{
    public class FaceEngine
    {
        private LBPHFaceRecognizer _recognizer;
        private UserController _userController;
        private List<User> _cachedUsers;
        private bool _isTrained = false;

        public FaceEngine()
        {
            // Initialisation du moteur LBPH
            // Paramètres : Radius, Neighbors, Grid X, Grid Y, Threshold (seuil de confiance)
            _recognizer = new LBPHFaceRecognizer(1, 8, 8, 8, 80);
            _userController = new UserController();
        }

        // 1. Charger et entraîner le modèle avec les visages en BD
        public bool TrainModel()
        {
            _cachedUsers = _userController.GetAllUsers();

            if (_cachedUsers.Count == 0) return false;

            List<Mat> faceImages = new List<Mat>();
            List<int> faceIds = new List<int>();

            foreach (var user in _cachedUsers)
            {
                if (user.UserPhoto != null && user.UserPhoto.Length > 0)
                {
                    Mat faceMat = new Mat();
                    // Décoder le BLOB (byte[]) en image Grayscale pour le moteur
                    CvInvoke.Imdecode(user.UserPhoto, Emgu.CV.CvEnum.ImreadModes.Grayscale, faceMat);

                    if (!faceMat.IsEmpty)
                    {
                        faceImages.Add(faceMat);
                        faceIds.Add(user.UserId);
                    }
                }
            }

            if (faceImages.Count > 0)
            {
                _recognizer.Train(faceImages.ToArray(), faceIds.ToArray());
                _isTrained = true;
                return true;
            }

            return false;
        }

        // 2. Prédire l'identité d'un visage détecté
        public User PredictUser(Mat capturedFace)
        {
            if (!_isTrained || capturedFace.IsEmpty) return null;

            // Préparation de l'image (même traitement qu'à l'inscription)
            Mat gray = new Mat();
            if (capturedFace.NumberOfChannels > 1)
                CvInvoke.CvtColor(capturedFace, gray, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
            else
                gray = capturedFace;

            CvInvoke.Resize(gray, gray, new System.Drawing.Size(100, 100));

            // Comparaison
            var result = _recognizer.Predict(gray);

            // result.Label est l'UserId, result.Distance est le score (bas = meilleur)
            if (result.Label != -1 && result.Distance < 80)
            {
                return _cachedUsers.FirstOrDefault(u => u.UserId == result.Label);
            }

            return null;
        }
    }
}