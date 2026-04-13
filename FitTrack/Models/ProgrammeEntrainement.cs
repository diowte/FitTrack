using SQLite;

namespace FitTrack.Models
{
    public class ProgrammeEntrainement
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; }
    }
}