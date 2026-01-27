using Emgu.CV;
using Emgu.CV.Structure;
using FaceDetector3._0.engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FaceDetector3._0.screens
{
    public partial class Login : Form
    {
        private VideoCapture _capture;
        private CascadeClassifier _faceDetector;
        private FaceEngine _faceEngine;
        private UserController _userController;
        // Anti-spam : pour ne pas enregistrer 50 passages à la seconde
        private int _lastRecognizedId = -1;
        private DateTime _lastLogTime = DateTime.MinValue;

        public Login()
        {
            InitializeComponent();
            _faceDetector = new CascadeClassifier("haarcascade_frontalface_default.xml");
            _faceEngine = new FaceEngine();
            _userController = new UserController();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // 1. Entraîner le moteur avec les utilisateurs en BD
            bool trainingDocsExist = _faceEngine.TrainModel();
            if (!trainingDocsExist)
            {
                MessageBox.Show("Aucun utilisateur enregistré en base de données. Veuillez d'abord faire des inscriptions.");
                //this.Close();
                return;
            }

            // 2. Démarrer la caméra
            _capture = new VideoCapture(0);
            _capture.ImageGrabbed += ProcessFrame;
            _capture.Start();
        }

        private void ProcessFrame(object sender, EventArgs e)
        {
            Mat frame = new Mat();
            if (_capture != null && _capture.Ptr != IntPtr.Zero)
            {
                _capture.Retrieve(frame);

                using (Mat gray = new Mat())
                {
                    CvInvoke.CvtColor(frame, gray, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
                    Rectangle[] faces = _faceDetector.DetectMultiScale(gray, 1.1, 10);

                    foreach (var face in faces)
                    {
                        // Dessiner le rectangle bleu pour la reconnaissance
                        CvInvoke.Rectangle(frame, face, new MCvScalar(255, 0, 0), 2);

                        // Tenter de reconnaître le visage
                        Mat faceZone = new Mat(gray, face);
                        User recognizedUser = _faceEngine.PredictUser(faceZone);

                        if (recognizedUser != null)
                        {
                            GererPointage(recognizedUser);

                            // Afficher le nom sur l'écran
                            CvInvoke.PutText(frame, recognizedUser.UserNom, new Point(face.X, face.Y - 10),
                                Emgu.CV.CvEnum.FontFace.HersheySimplex, 1.0, new MCvScalar(0, 255, 0), 2);
                        }
                    }
                }
                picLogin.Image = frame;
            }
        }

        private void GererPointage(User user)
        {
            // Délai de sécurité de 30 secondes pour le même utilisateur
            if (user.UserId == _lastRecognizedId && (DateTime.Now - _lastLogTime).TotalSeconds < 30)
                return;

            // Enregistrer en BD via le Controller
            string type = _userController.LogAttendance(user.UserId);

            _lastRecognizedId = user.UserId;
            _lastLogTime = DateTime.Now;

            // Mettre à jour l'UI (via Invoke car on est dans un thread différent)
            this.Invoke(new Action(() => {
                lblStatut.Text = $"Bonjour {user.UserPrenom}, {type} enregistrée à {DateTime.Now:HH:mm:ss}";
                lblStatut.ForeColor = (type == "ENTREE") ? Color.Green : Color.Orange;
            }));
        }

       
    }

}
