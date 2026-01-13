using System;
using System.Collections.Generic;
using System.Text;

namespace FaceDetector3._0.models
{
    internal class User
    {
        private int userId;
        private string userNom;
        private string userPrenom;
        private string userEmail;
        private string userPassword;
        private String userPhoto;
        public int UserId { get => userId; set => userId = value; }
        public string UserNom { get => userNom; set => userNom = value; }
        public string UserPrenom { get => userPrenom; set => userPrenom = value; }
        public string UserEmail { get => userEmail; set => userEmail = value; }
        public string UserPassword { get => userPassword; set => userPassword = value; }
        public string UserPhoto { get => userPhoto; set => userPhoto = value; }

    }
}
