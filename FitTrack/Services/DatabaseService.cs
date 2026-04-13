using SQLite;
using FitTrack.Models;

namespace FitTrack.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public async Task Init()
        {
            if (_database != null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "fittrack_final.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Utilisateur>();
            await _database.CreateTableAsync<ProgrammeEntrainement>();
            await _database.CreateTableAsync<SeanceEntrainement>();
        }

        // Utilisateurs
        public Task<int> AddUtilisateur(Utilisateur user) => _database!.InsertAsync(user);
        public Task<int> UpdateUtilisateur(Utilisateur user) => _database!.UpdateAsync(user);
        public Task<int> DeleteUtilisateur(Utilisateur user) => _database!.DeleteAsync(user);
        public Task<List<Utilisateur>> GetUtilisateurs() => _database!.Table<Utilisateur>().ToListAsync();

        // Programmes
        public Task<int> AddProgramme(ProgrammeEntrainement programme) => _database!.InsertAsync(programme);
        public Task<int> UpdateProgramme(ProgrammeEntrainement programme) => _database!.UpdateAsync(programme);
        public Task<int> DeleteProgramme(ProgrammeEntrainement programme) => _database!.DeleteAsync(programme);
        public Task<List<ProgrammeEntrainement>> GetProgrammes() => _database!.Table<ProgrammeEntrainement>().ToListAsync();

        // Séances
        public Task<int> AddSeance(SeanceEntrainement seance) => _database!.InsertAsync(seance);
        public Task<int> UpdateSeance(SeanceEntrainement seance) => _database!.UpdateAsync(seance);
        public Task<int> DeleteSeance(SeanceEntrainement seance) => _database!.DeleteAsync(seance);
        public Task<List<SeanceEntrainement>> GetSeances() => _database!.Table<SeanceEntrainement>().ToListAsync();
    }
}