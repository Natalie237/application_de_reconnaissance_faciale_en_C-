using Dapper;
using Emgu.CV;
using Emgu.CV.CvEnum;
using System.Data.SQLite;

internal class UserController
{
    private readonly string _connectionString = "Data Source=projetcsharp.db;Version=3;";

    public UserController()
    {
        // Initialisation de la base de données
        using (var db = new SQLiteConnection(_connectionString))
        {
            db.Open(); // On ouvre explicitement

            // Table Users
            db.Execute(@"CREATE TABLE IF NOT EXISTS Users (
                            UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                            UserNom TEXT,
                            UserPrenom TEXT,
                            UserEmail TEXT,
                            UserPassword TEXT,
                            UserPhoto BLOB)");

            // Table Pointages
            db.Execute(@"CREATE TABLE IF NOT EXISTS Pointages (
                            PointageId INTEGER PRIMARY KEY AUTOINCREMENT,
                            UserId INTEGER,
                            DateHeure TEXT, 
                            TypeAction TEXT)");
        }
    }

    public bool RegisterUser(User user, Mat faceMat)
    {
        try
        {
            if (faceMat == null || faceMat.IsEmpty) return false;

            // Prétraitement
            using (Mat grayFace = new Mat())
            {
                // On vérifie si l'image est déjà en gris ou pas
                if (faceMat.NumberOfChannels > 1)
                    CvInvoke.CvtColor(faceMat, grayFace, ColorConversion.Bgr2Gray);
                else
                    faceMat.CopyTo(grayFace);

                CvInvoke.Resize(grayFace, grayFace, new Size(100, 100));
                user.UserPhoto = MatToBytes(grayFace);
            }

            using (var db = new SQLiteConnection(_connectionString))
            {
                db.Open();
                // Utilisation de paramètres explicites pour éviter tout conflit de mapping Dapper
                string sql = @"INSERT INTO Users (UserNom, UserPrenom, UserEmail, UserPassword, UserPhoto) 
                               VALUES (@UserNom, @UserPrenom, @UserEmail, @UserPassword, @UserPhoto)";

                int rowsAffected = db.Execute(sql, user);
                return rowsAffected > 0;
            }
        }
        catch (Exception ex)
        {
            // IMPORTANT : Affiche l'erreur réelle dans la console de debug (F5)
            System.Diagnostics.Debug.WriteLine("ERREUR SQL : " + ex.Message);
            return false;
        }
    }

    public List<User> GetAllUsers()
    {
        var users = new List<User>();
        // Ici, ajoutez la logique pour récupérer tous les utilisateurs depuis la base de données.
        // Exemple fictif :
         using (var connection = new SQLiteConnection(_connectionString))
        {
            connection.Open();
            var command = @"SELECT UserId, UserNom, UserPrenom, UserEmail, UserPassword, UserPhoto FROM Users";
            using (var reader = connection.ExecuteReader(command))
            {
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserId = reader.GetInt32(0),
                        UserNom = reader.GetString(1),
                        UserPrenom = reader.GetString(2),
                        UserEmail = reader.GetString(3),
                        UserPassword = reader.GetString(4),
                        UserPhoto = reader.IsDBNull(5) ? null : (byte[])reader[5]
                    });
                }
            }
         }
        return users;
    }

    // Ajoutez cette méthode à la classe UserController pour corriger l'erreur CS0103
    private byte[] MatToBytes(Mat mat)
    {
        if (mat == null || mat.IsEmpty) return Array.Empty<byte>();

        // Utiliser Imencode pour transformer le Mat en format image réel (JPG)
        using (var vector = new Emgu.CV.Util.VectorOfByte())
        {
            CvInvoke.Imencode(".jpg", mat, vector);
            return vector.ToArray();
        }
    }

    // Ta méthode GetAllUsers() est correcte, mais assure-toi que BytesToMat dans FaceEngine 
    // utilise Imdecode pour faire l'inverse

    public TimeSpan GetWeeklyWorkTime(int userId, DateTime startOfWeek)
    {
        DateTime endOfWeek = startOfWeek.AddDays(7);
        TimeSpan totalDuration = TimeSpan.Zero;

        using (var db = new SQLiteConnection(_connectionString))
        {
            // Récupérer tous les logs de la semaine pour cet utilisateur
            var logs = db.Query<dynamic>(
                @"SELECT DateHeure, TypeAction 
              FROM Pointages 
              WHERE UserId = @id AND DateHeure BETWEEN @start AND @end 
              ORDER BY DateHeure ASC",
                new { id = userId, start = startOfWeek, end = endOfWeek }).ToList();

            for (int i = 0; i < logs.Count - 1; i++)
            {
                // On cherche une paire : une ENTREE suivie d'une SORTIE
                if (logs[i].TypeAction == "ENTREE" && logs[i + 1].TypeAction == "SORTIE")
                {
                    DateTime entree = DateTime.Parse(logs[i].DateHeure.ToString());
                    DateTime sortie = DateTime.Parse(logs[i + 1].DateHeure.ToString());

                    totalDuration += (sortie - entree);

                    // On saute l'élément suivant car il a déjà été traité comme 'SORTIE'
                    i++;
                }
            }
        }
        return totalDuration;
    }

    public string LogAttendance(int userId)
    {
        try
        {
            using (var db = new System.Data.SQLite.SQLiteConnection(_connectionString))
            {
                db.Open();

                //1. Recherche du dernier pointage de l'utilisateur

                // On recupere le type d'action du pointage le plus recent (ORDER BY DateHeure DESC)
                string sqlLastAction = @"SELECT TypeAction FROM pointages WHERE UserId = @id ORDER BY PointageId DESC LIMIT 1";
                var lastAction = db.QueryFirstOrDefault<string>(sqlLastAction, new { id = userId });

                //2. determination de la nouvelle action (Alternance)
                //Si pas de dernier passage, ou si c'etait une sortie, on cree une Entree
                string newAction = (lastAction == "ENTREE") ? "SORTIE" : "ENTREE";
                // 3. Insertion du nouveau pointage

                string sqlInsert = @"INSERT INTO Pointages(UserId,DateHeure,TypeAction) VALUES(@id,@dt,@type)";
                db.Execute(sqlInsert, new { id = userId, dt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), type = newAction });

                return newAction;
            }

        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            return "Erreur: " + ex.Message.ToString();
        }
    }
}