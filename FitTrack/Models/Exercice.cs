using SQLite;

namespace FitTrack.Models
{
    public class Exercice
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Categorie { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}