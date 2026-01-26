using System;
using System.Drawing;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using FaceDetector3._0.controllers;

namespace FaceDetector3._0.screens
{
    public partial class Register : Form
    {
        // Variables pour la caméra et la détection
        private VideoCapture _capture;
        private CascadeClassifier _faceDetector;
        private Mat _frame = new Mat(); // Image brute de la webcam
        private Mat _extractedFace;     // Visage détecté pour la BD
        private UserController _userController = new UserController();
        public static string appPath = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string v = Path.Combine(appPath, "haarcascade_frontalface_default.xml");
        string xmlPath = v;

        public Register()
        {
            InitializeComponent();
            
        // Charger le fichier XML (doit être dans le dossier bin/Debug)
        _faceDetector = new CascadeClassifier(xmlPath);
        }

        private void Register_Load(object sender, EventArgs e)
        {
            try
            {
                _capture = new VideoCapture(0); // 0 = webcam par défaut
                _capture.ImageGrabbed += ProcessFrame;
                _capture.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur caméra : " + ex.Message);
            }
        }

        private void ProcessFrame(object sender, EventArgs e)
        {
            if (_capture != null && _capture.Ptr != IntPtr.Zero)
            {
                _capture.Retrieve(_frame);

                // Détection faciale pour l'affichage
                using (Mat gray = new Mat())
                {
                    CvInvoke.CvtColor(_frame, gray, ColorConversion.Bgr2Gray);
                    Rectangle[] faces = _faceDetector.DetectMultiScale(gray, 1.1, 10);

                    foreach (var face in faces)
                    {
                        // Dessiner le rectangle sur le flux vidéo
                        CvInvoke.Rectangle(_frame, face, new MCvScalar(0, 255, 0), 2);

                        // Capturer le visage détecté (on garde une copie)
                        _extractedFace = new Mat(gray, face);
                    }
                }

                // Afficher le flux dans la PictureBox (Nomme la tienne picWebcam dans le designer)
                //picWebcam.Image = _frame.ToBitmap();
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (_extractedFace == null || _extractedFace.IsEmpty)
            {
                MessageBox.Show("Aucun visage détecté !");
                return;
            }

            var user = new User
            {
                UserNom = txtNom.Text,
                UserPrenom = txtPrenom.Text,
                UserEmail = txtEmail.Text,
                UserPassword = txtPassword.Text
            };

            if (_userController.RegisterUser(user, _extractedFace))
            {
                MessageBox.Show("Utilisateur enregistré !");
                txtNom.Clear(); // etc...
            }
        }

        // Très important : Libérer la caméra quand on ferme la fenêtre
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_capture != null) _capture.Dispose();
            base.OnFormClosing(e);
        }
    }
}