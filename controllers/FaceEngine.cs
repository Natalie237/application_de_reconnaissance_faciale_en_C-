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
            _isTrained = false; // Reset avant de commencer
            _cachedUsers = _userController.GetAllUsers();

            if (_cachedUsers == null || _cachedUsers.Count == 0) return false;

            List<Mat> faceImages = new List<Mat>();
            List<int> faceIds = new List<int>();

            for (int i = 0; i < _cachedUsers.Count; i++)
            {
                if (_cachedUsers[i].UserPhoto != null && _cachedUsers[i].UserPhoto.Length > 0)
                {
                    Mat face = BytesToMat(_cachedUsers[i].UserPhoto);
                    if (!face.IsEmpty)
                    {
                        faceImages.Add(face);
                        faceIds.Add(i);
                    }
                }
            }

            if (faceImages.Count > 0)
            {
                try
                {
                    // IMPORTANT : Convertir en Array pour OpenCV
                    _recognizer.Train(faceImages.ToArray(), faceIds.ToArray());
                    _isTrained = true;
                    return true;
                }
                catch (Exception e)
                {
                    MessageBox.Show("Erreur Entraînement : " + e.Message);
                    return false;
                }
            }
            return false;
        }

        // 2. Prédire l'identité d'un visage détecté
        public User PredictUser(Mat capturedFace)
        {
          if(!_isTrained || capturedFace == null)
            {
                return null;
            }
            // preparation de l'image en gris et 100*100 comme a l'inscription
            Mat grayFace = new Mat();
            if (capturedFace.NumberOfChannels > 1)
            {
                CvInvoke.CvtColor(capturedFace, grayFace, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
            }
            else
            {
                capturedFace.CopyTo(grayFace);
            }
            CvInvoke.Resize(grayFace,grayFace,new Size(100,100));

            //prediction

            var result = _recognizer.Predict(grayFace);
            // result.Label correspond a l'index i stocke lors du Train
            // result.Distance est le score( plus il est bas, plus c'est precis)

            if(result.Label != -1 && result.Distance < 100) // Seuil de confiance
            {
                return _cachedUsers[result.Label];
            }
                return null;
        }

        private Mat BytesToMat(byte[] bytes)
        {
            Mat mat = new Mat();
            CvInvoke.Imdecode(bytes, Emgu.CV.CvEnum.ImreadModes.Grayscale, mat);
            return mat;
        }
    }
}