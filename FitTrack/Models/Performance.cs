using SQLite;
namespace FitTrack.Models
{
    public class Performance
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string NomExercice { get; set; } = string.Empty;
        public double Poids { get; set; }

        public int Repetitions { get; set; }

        public int DureeSecondes { get; set; }

        public DateTime DateEnregistrement { get; set; }
    }
}