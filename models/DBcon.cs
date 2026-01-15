using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;

namespace FaceDetector3._0.models
{
    internal class DBcon
    {
        private readonly string _connexionString = "dsn=test_adonet";

        private OdbcConnection GetConnection()
        {
            var conn = new OdbcConnection(_connexionString);
            conn.Open();
            return conn;
        }

        // Récupère l'utilisateur par id (label du recognizer)
        public User? GetUserById(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT userId, userNom, userPrenom, userEmail, userPassword, userPhoto FROM Users WHERE userId = ?";
            cmd.Parameters.Add("userId", OdbcType.Int).Value = id;

            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            return new User
            {
                UserId = rdr.GetInt32(0),
                UserNom = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1),
                UserPrenom = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2),
                UserEmail = rdr.IsDBNull(3) ? string.Empty : rdr.GetString(3),
                UserPassword = rdr.IsDBNull(4) ? string.Empty : rdr.GetString(4),
                UserPhoto = rdr.IsDBNull(5) ? null : rdr.GetString(5)
            };
        }

        // Insère un pointage (scan). Table attendue: Attendance(userId INT, scannedAt DATETIME)
        public void InsertScan(int userId, DateTime scannedAt)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Attendance (userId, scannedAt) VALUES (?, ?)";
            cmd.Parameters.Add("userId", OdbcType.Int).Value = userId;
            cmd.Parameters.Add("scannedAt", OdbcType.DateTime).Value = scannedAt;
            cmd.ExecuteNonQuery();
        }

        // Récupère tous les scans d'un utilisateur entre deux dates
        public List<DateTime> GetScansForUserBetween(int userId, DateTime from, DateTime to)
        {
            var list = new List<DateTime>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT scannedAt FROM Attendance WHERE userId = ? AND scannedAt BETWEEN ? AND ? ORDER BY scannedAt";
            cmd.Parameters.Add("userId", OdbcType.Int).Value = userId;
            cmd.Parameters.Add("from", OdbcType.DateTime).Value = from;
            cmd.Parameters.Add("to", OdbcType.DateTime).Value = to;

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                if (!rdr.IsDBNull(0))
                    list.Add(rdr.GetDateTime(0));
            }

            return list;
        }
    }
}
