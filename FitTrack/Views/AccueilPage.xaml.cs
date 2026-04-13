using FitTrack.Services;

namespace FitTrack.Views;

public partial class AccueilPage : ContentPage
{
    private readonly DatabaseService _database = new DatabaseService();

    public AccueilPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            dateAujourdhuiLabel.Text = $"Aujourd'hui : {DateTime.Now:dddd dd MMMM yyyy}";
            await _database.Init();
            await ChargerResume();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur Accueil", ex.ToString(), "OK");
        }
    }

    private async Task ChargerResume()
    {
        var utilisateurs = await _database.GetUtilisateurs();
        var programmes = await _database.GetProgrammes();
        var seances = await _database.GetSeances();

        totalUtilisateursLabel.Text = utilisateurs.Count.ToString();
        totalProgrammesLabel.Text = programmes.Count.ToString();
        totalSeancesLabel.Text = seances.Count.ToString();
        totalMinutesLabel.Text = seances.Sum(s => s.DureeMinutes).ToString();

        double moyenne = seances.Count > 0 ? seances.Average(s => s.DureeMinutes) : 0;
        dureeMoyenneLabel.Text = $"{moyenne:F1} min";

        int aujourdHui = seances.Count(s => s.DateSeance.Date == DateTime.Today);
        seancesAujourdhuiLabel.Text = aujourdHui.ToString();

        var dernierUtilisateur = utilisateurs.OrderByDescending(u => u.Id).FirstOrDefault();
        var dernierProgramme = programmes.OrderByDescending(p => p.Id).FirstOrDefault();
        var derniereSeance = seances.OrderByDescending(s => s.DateSeance).FirstOrDefault();

        dernierUtilisateurLabel.Text = dernierUtilisateur != null
            ? $"👤 Dernier utilisateur : {dernierUtilisateur.Nom}"
            : "👤 Dernier utilisateur : Aucun";

        dernierProgrammeLabel.Text = dernierProgramme != null
            ? $"📋 Dernier programme : {dernierProgramme.Nom}"
            : "📋 Dernier programme : Aucun";

        derniereSeanceLabel.Text = derniereSeance != null
            ? $"🔥 Dernière séance : {derniereSeance.NomProgramme} - {derniereSeance.DateSeance:dd/MM/yyyy HH:mm}"
            : "🔥 Dernière séance : Aucune";
    }
}