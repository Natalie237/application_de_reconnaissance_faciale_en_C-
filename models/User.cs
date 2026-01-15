using System;

namespace FaceDetector3._0.models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserNom { get; set; } = string.Empty;
        public string UserPrenom { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
        public string? UserPhoto { get; set; }
    }
}
