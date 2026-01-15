using System;
using System.Data.SQLite;

public class TimeTrackingService
{
    private readonly DatabaseService _db = new DatabaseService();

    public void HandlePointage(int personnelId)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        string today = DateTime.Now.ToString("yyyy-MM-dd");

        var checkCmd = new SQLiteCommand(
            "SELECT Id, HeureEntree, HeureSortie FROM Pointage WHERE PersonnelId=@pid AND Date=@date",
            conn
        );
        checkCmd.Parameters.AddWithValue("@pid", personnelId);
        checkCmd.Parameters.AddWithValue("@date", today);

        var reader = checkCmd.ExecuteReader();

        if (!reader.Read())
        {
            // Entrée
            var insert = new SQLiteCommand(
                "INSERT INTO Pointage (PersonnelId, Date, HeureEntree) VALUES (@pid, @date, @heure)",
                conn
            );
            insert.Parameters.AddWithValue("@pid", personnelId);
            insert.Parameters.AddWithValue("@date", today);
            insert.Parameters.AddWithValue("@heure", DateTime.Now.ToString("HH:mm:ss"));
            insert.ExecuteNonQuery();
        }
        else if (reader["HeureSortie"] == DBNull.Value)
        {
            // Sortie
            var update = new SQLiteCommand(
                "UPDATE Pointage SET HeureSortie=@heure WHERE Id=@id",
                conn
            );
            update.Parameters.AddWithValue("@heure", DateTime.Now.ToString("HH:mm:ss"));
            update.Parameters.AddWithValue("@id", reader["Id"]);
            update.ExecuteNonQuery();
        }
    }
}
