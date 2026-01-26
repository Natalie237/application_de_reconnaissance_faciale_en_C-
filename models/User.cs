using System.Runtime.CompilerServices;

public class User
{
    public int UserId { get; set; }
    public string UserNom { get; set; } = string.Empty;
    public string UserPrenom { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;
    

    // Pour l'Option B, on stocke les données binaires directement
    public byte[]? UserPhoto { get; set; }
}