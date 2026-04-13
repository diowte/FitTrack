using SQLite;

namespace FitTrack.Models
{
    public class SeanceEntrainement
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime DateSeance { get; set; }

        public string NomProgramme { get; set; } = string.Empty;

        public int DureeMinutes { get; set; }

        public string Notes { get; set; } = string.Empty;
        public int ProgrammeId { get; set; }
    }
}