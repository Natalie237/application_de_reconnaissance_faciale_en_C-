using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using Dapper; // Pour simplifier les requêtes SQL
using Emgu.CV;
using Emgu.CV.CvEnum;
using Windows.Storage;

namespace FaceDetector3._0.controllers
{
    internal class UserController
    {
        public static string appPath = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string v = Path.Combine(appPath, "haarcascade_frontalface_default.xml");
        string xmlPath = v;
        private readonly string _connectionString = "Data Source=projetcsharp.db;Version=3;";

        public UserController()
        {
            // Initialisation de la base de données si elle n'existe pas
            using var db = new SQLiteConnection(_connectionString);
            db.Open();
            {
                db.Execute(@"CREATE TABLE IF NOT EXISTS Users (
                                UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                                UserNom TEXT,
                                UserPrenom TEXT,
                                UserEmail TEXT,
                                UserPassword TEXT,
                                UserPhoto BLOB)");

                db.Execute(@"CREATE TABLE IF NOT EXISTS Pointages (
                                PointageId INTEGER PRIMARY KEY AUTOINCREMENT,
                                UserId INTEGER,
                                DateHeure DATETIME,
                                TypeAction TEXT)");
            }
        }

        // --- SECTION INSCRIPTION ---

        public bool RegisterUser(User user, Mat faceMat)
        {
            try
            {
                // Prétraitement de l'image (Grayscale + Resize 100x100)
                Mat grayFace = new Mat();
                CvInvoke.CvtColor(faceMat, grayFace, ColorConversion.Bgr2Gray);
                CvInvoke.Resize(grayFace, grayFace, new Size(100, 100));

                // Conversion Mat vers byte[] (Option B)
                user.UserPhoto = MatToBytes(grayFace);

                using (var db = new SQLiteConnection(_connectionString))
                {
                    string sql = @"INSERT INTO Users (UserNom, UserPrenom, UserEmail, UserPassword, UserPhoto) 
                                   VALUES (@UserNom, @UserPrenom, @UserEmail, @UserPassword, @UserPhoto)";
                    db.Execute(sql, user);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur Inscription : " + ex.Message);
                return false;
            }
        }

        // --- SECTION POINTAGE (CONNEXION) ---

        public string LogAttendance(int userId)
        {
            using (var db = new SQLiteConnection(_connectionString))
            {
                // Vérifier le dernier passage pour alterner Entrée/Sortie
                var lastAction = db.QueryFirstOrDefault<string>(
                    "SELECT TypeAction FROM Pointages WHERE UserId = @id ORDER BY DateHeure DESC LIMIT 1",
                    new { id = userId });

                string newAction = (lastAction == "ENTREE") ? "SORTIE" : "ENTREE";

                db.Execute("INSERT INTO Pointages (UserId, DateHeure, TypeAction) VALUES (@id, @dt, @type)",
                    new { id = userId, dt = DateTime.Now, type = newAction });

                return newAction;
            }
        }

        // --- UTILS ---

        public List<User> GetAllUsers()
        {
            using (var db = new SQLiteConnection(_connectionString))
            {
                return db.Query<User>("SELECT * FROM Users").ToList();
            }
        }

        private byte[] MatToBytes(Mat mat)
        {
            using (var vector = new Emgu.CV.Util.VectorOfByte())
            {
                CvInvoke.Imencode(".jpg", mat, vector);
                return vector.ToArray();
            }
        }
    }
}