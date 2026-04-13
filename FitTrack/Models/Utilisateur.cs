using SQLite;

namespace FitTrack.Models
{
    public class Utilisateur
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public int Age { get; set; }

        public double Poids { get; set; }

        public string Objectif { get; set; } = string.Empty;
    }
}