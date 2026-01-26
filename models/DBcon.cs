using System.Data.SQLite;
using Dapper;

public class DatabaseService
{
    private string _connectionString = "Data Source=face_database.db;Version=3;";

    public void SaveUser(User user)
    {
        using (var db = new SQLiteConnection(_connectionString))
        {
            string sql = @"INSERT INTO Users (UserNom, UserPrenom, UserEmail, UserPassword, UserPhoto) 
                           VALUES (@UserNom, @UserPrenom, @UserEmail, @UserPassword, @UserPhoto)";
            db.Execute(sql, user);
        }
    }

    public void AddPointage(int userId)
    {
        using (var db = new SQLiteConnection(_connectionString))
        {
            string sql = "INSERT INTO Pointages (UserId, DateHeure) VALUES (@id, @dt)";
            db.Execute(sql, new { id = userId, dt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
        }
    }

    public List<User> GetAllUsers()
    {
        using (var db = new SQLiteConnection(_connectionString))
        {
            return db.Query<User>("SELECT * FROM Users").ToList();
        }
    }
}