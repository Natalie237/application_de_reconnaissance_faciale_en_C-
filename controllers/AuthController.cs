using System;
using System.Linq;
using Emgu.CV;
using FaceDetector3._0.models;

namespace FaceDetector3._0.controllers
{
    internal class AuthController
    {
        private readonly FaceRecognitionService _faceService;
        private readonly DBcon _db;
        // seuil empirique : ajuster (plus petit = meilleure correspondance)
        private const double DefaultDistanceThreshold = 60.0;

        public AuthController(FaceRecognitionService faceService, DBcon db)
        {
            _faceService = faceService ?? throw new ArgumentNullException(nameof(faceService));
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        // Tente de reconnaître et enregistre le pointage si la distance est suffisante.
        // Retourne (success, message, user)
        public (bool Success, string Message, User? User) AuthenticateAndLog(Mat frame, double threshold = DefaultDistanceThreshold)
        {
            if (frame == null) return (false, "Frame nulle.", null);

            var results = _faceService.Recognize(frame);
            if (results.Count == 0) return (false, "Aucun visage détecté.", null);

            // Choisir la meilleure correspondance (distance la plus faible)
            var best = results.OrderBy(r => r.Distance).First();

            if (best.Label < 0)
                return (false, "Visage non reconnu (label invalide).", null);

            if (best.Distance > threshold)
                return (false, $"Correspondance trop faible (distance {best.Distance:F1}).", null);

            // Récupérer l'utilisateur depuis la base (ici label == userId)
            var user = _db.GetUserById(best.Label);
            if (user == null)
                return (false, $"Utilisateur introuvable pour l'id {best.Label}.", null);

            // Enregistrer le pointage
            try
            {
                _db.InsertScan(user.UserId, DateTime.Now);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de l'enregistrement du pointage : {ex.Message}", user);
            }

            return (true, $"Pointage enregistré pour {user.UserPrenom} {user.UserNom}.", user);
        }
    }
}
