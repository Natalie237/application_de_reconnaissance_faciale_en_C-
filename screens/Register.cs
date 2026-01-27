using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using FaceDetector3._0.controllers;
using FaceDetector3._0.engine;
using System;
using System.Drawing;
using System.Windows.Forms;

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

                // ... (ton code de détection reste identique) ...
                using (Mat gray = new Mat())
                {
                    CvInvoke.CvtColor(_frame, gray, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);
                    Rectangle[] faces = _faceDetector.DetectMultiScale(gray, 1.1, 10);

                    foreach (var face in faces)
                    {
                        // Dessiner le rectangle bleu pour la reconnaissance
                        CvInvoke.Rectangle(_frame, face, new MCvScalar(255, 0, 0), 2);

                      
                    }
                }
                // SOLUTION : Utiliser Invoke pour mettre à jour la PictureBox
                if (picWebcam.IsHandleCreated)
                {
                    picWebcam.Invoke(new Action(() =>
                    {
                        // On convertit le Mat en Bitmap pour l'affichage
                        picWebcam.Image = _frame;
                    }));
                }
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

        private void btnTakePicture_Click(object sender, EventArgs e)
        {
            if (_frame == null || _frame.IsEmpty)
            {
                MessageBox.Show("La caméra n'est pas prête.");
                return;
            }

            // 1. Convertir en niveaux de gris pour la détection
            using (Mat gray = new Mat())
            {
                CvInvoke.CvtColor(_frame, gray, ColorConversion.Bgr2Gray);

                // 2. Détecter le visage sur l'image actuelle
                Rectangle[] faces = _faceDetector.DetectMultiScale(gray, 1.1, 10);

                if (faces.Length > 0)
                {
                    // 3. On prend le premier visage détecté
                    // On fait une COPIE (.Clone) pour éviter que l'image ne change avec le flux vidéo
                    _extractedFace = new Mat(gray, faces[0]).Clone();

                    // 4. Afficher le visage capturé dans une PictureBox de prévisualisation (optionnel)
                    if (picPreview.Image != null) { 
                       picPreview.Image.Dispose();
                    }
                    picPreview.Image = _extractedFace;
                    // Si tu as une deuxième PictureBox pour montrer la photo prise :
                    // picPreview.Image = _extractedFace.ToBitmap();

                    MessageBox.Show("Photo capturée avec succès ! Vous pouvez maintenant vous enregistrer.");
                }
                else
                {
                    MessageBox.Show("Aucun visage détecté sur l'image. Réessayez.");
                }
            }
        }

        private void btnEnregistrer_Click_1(object sender, EventArgs e)
        {
            // 1. Vérification : Est-ce qu'une photo a été prise ?
            if (_extractedFace == null || _extractedFace.IsEmpty)
            {
                MessageBox.Show("Veuillez d'abord prendre une photo avec le bouton 'Take Picture'.",
                                "Photo manquante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Vérification : Les champs obligatoires sont-ils remplis ?
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Le nom et l'email sont obligatoires.",
                                "Données manquantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. Création de l'objet User à partir de ton modèle
                User newUser = new User
                {
                    UserNom = txtNom.Text.Trim(),
                    UserPrenom = txtPrenom.Text.Trim(),
                    UserEmail = txtEmail.Text.Trim(),
                    UserPassword = txtPassword.Text // Note : En prod, hachez ce mot de passe !
                };

                // 4. Appel au contrôleur pour l'insertion (Option B : image en BLOB)
                // Le contrôleur s'occupe de redimensionner et convertir le Mat en byte[]
                bool isSaved = _userController.RegisterUser(newUser, _extractedFace);

                if (isSaved)
                {
                    MessageBox.Show($"L'utilisateur {newUser.UserNom} a été enregistré avec succès !",
                                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Nettoyage de l'interface
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("L'enregistrement a échoué. Vérifiez la base de données.",
                                    "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur technique : " + ex.ToString()); // ex.ToString() donnera le détail de l'erreur SQLite
            }
        }

        private void ResetForm()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            _extractedFace = null; // On vide la capture pour le suivant
                                   // Si tu as une PictureBox de preview, vide-la aussi :
                                   // picPreview.Image = null;
        }
    }
}