using FitTrack.Models;
using FitTrack.Services;

namespace FitTrack.Views;

public partial class HistoriquePage : ContentPage
{
    private readonly DatabaseService _database = new DatabaseService();
    private List<SeanceEntrainement> _toutesLesSeances = new();
    private SeanceEntrainement? _seanceSelectionnee;

    public HistoriquePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _database.Init();
        await ChargerProgrammes();
        await ChargerSeances();
    }

    private async Task ChargerProgrammes()
    {
        var programmes = await _database.GetProgrammes();
        programmePicker.ItemsSource = programmes;
        filtreProgrammePicker.ItemsSource = programmes;
    }

    private async Task ChargerSeances()
    {
        _toutesLesSeances = await _database.GetSeances();
        var seancesTriees = _toutesLesSeances.OrderByDescending(s => s.DateSeance).ToList();
        seancesCollection.ItemsSource = seancesTriees;
        MettreAJourStatistiques(seancesTriees);
        ChargerGraphique(seancesTriees);
    }

    private void MettreAJourStatistiques(List<SeanceEntrainement> seances)
    {
        int totalSeances = seances.Count;
        int totalMinutes = seances.Sum(s => s.DureeMinutes);
        double moyenne = totalSeances > 0 ? seances.Average(s => s.DureeMinutes) : 0;

        totalSeancesLabel.Text = $"🔥 Total séances : {totalSeances}";
        totalMinutesLabel.Text = $"⏱️ Total minutes : {totalMinutes}";
        moyenneMinutesLabel.Text = $"📊 Durée moyenne : {moyenne:F1} min";
    }

    private void ChargerGraphique(List<SeanceEntrainement> seances)
    {
        double largeurMax = 250;
        int maxDuree = seances.Count > 0 ? seances.Max(s => s.DureeMinutes) : 1;

        var barres = seances
            .OrderByDescending(s => s.DateSeance)
            .Take(5)
            .Select(s => new BarreGraphique
            {
                Titre = $"{s.NomProgramme} - {s.DateSeance:dd/MM}",
                LargeurBarre = maxDuree > 0 ? (s.DureeMinutes / (double)maxDuree) * largeurMax : 0,
                ValeurTexte = $"{s.DureeMinutes} min"
            })
            .ToList();

        graphiqueCollection.ItemsSource = barres;
    }

    private async void OnAjouterSeanceClicked(object sender, EventArgs e)
    {
        var programme = programmePicker.SelectedItem as ProgrammeEntrainement;

        if (programme == null)
        {
            await DisplayAlert("Attention", "Veuillez choisir un programme.", "OK");
            return;
        }

        if (!int.TryParse(dureeEntry.Text, out int duree) || duree <= 0)
        {
            await DisplayAlert("Attention", "Veuillez entrer une durée valide.", "OK");
            return;
        }

        var seance = new SeanceEntrainement
        {
            DateSeance = DateTime.Now,
            NomProgramme = programme.Nom,
            ProgrammeId = programme.Id,
            DureeMinutes = duree,
            Notes = notesEditor.Text ?? ""
        };

        await _database.AddSeance(seance);
        await DisplayAlert("Succès", "Séance ajoutée !", "OK");
        ViderFormulaire();
        await ChargerSeances();
    }

    private async void OnModifierSeanceClicked(object sender, EventArgs e)
    {
        if (_seanceSelectionnee == null)
        {
            await DisplayAlert("Attention", "Veuillez sélectionner une séance.", "OK");
            return;
        }

        var programme = programmePicker.SelectedItem as ProgrammeEntrainement;

        if (programme == null)
        {
            await DisplayAlert("Attention", "Veuillez choisir un programme.", "OK");
            return;
        }

        if (!int.TryParse(dureeEntry.Text, out int duree) || duree <= 0)
        {
            await DisplayAlert("Attention", "Veuillez entrer une durée valide.", "OK");
            return;
        }

        _seanceSelectionnee.NomProgramme = programme.Nom;
        _seanceSelectionnee.ProgrammeId = programme.Id;
        _seanceSelectionnee.DureeMinutes = duree;
        _seanceSelectionnee.Notes = notesEditor.Text ?? "";

        await _database.UpdateSeance(_seanceSelectionnee);
        await DisplayAlert("Succès", "Séance modifiée !", "OK");
        ViderFormulaire();
        await ChargerSeances();
    }

    private async void OnDeleteSeanceClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var seance = button?.CommandParameter as SeanceEntrainement;

        if (seance != null)
        {
            bool confirm = await DisplayAlert("Confirmation", "Supprimer cette séance ?", "Oui", "Non");
            if (confirm)
            {
                await _database.DeleteSeance(seance);
                await ChargerSeances();
            }
        }
    }

    private void OnSeanceSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _seanceSelectionnee = e.CurrentSelection.FirstOrDefault() as SeanceEntrainement;

        if (_seanceSelectionnee != null)
        {
            dureeEntry.Text = _seanceSelectionnee.DureeMinutes.ToString();
            notesEditor.Text = _seanceSelectionnee.Notes;

            var programme = (programmePicker.ItemsSource as List<ProgrammeEntrainement>)?
                .FirstOrDefault(p => p.Id == _seanceSelectionnee.ProgrammeId);

            programmePicker.SelectedItem = programme;
        }
    }

    private void OnAnnulerSelectionClicked(object sender, EventArgs e)
    {
        _seanceSelectionnee = null;
        seancesCollection.SelectedItem = null;
        ViderFormulaire();
    }

    private void ViderFormulaire()
    {
        programmePicker.SelectedItem = null;
        dureeEntry.Text = "";
        notesEditor.Text = "";
    }

    private void OnFiltreProgrammeChanged(object sender, EventArgs e)
    {
        AppliquerFiltres();
    }

    private void OnSearchSeanceTextChanged(object sender, TextChangedEventArgs e)
    {
        AppliquerFiltres();
    }

    private void OnResetFiltreClicked(object sender, EventArgs e)
    {
        filtreProgrammePicker.SelectedItem = null;
        searchSeanceEntry.Text = "";
        AppliquerFiltres();
    }

    private void AppliquerFiltres()
    {
        var programmeSelectionne = filtreProgrammePicker.SelectedItem as ProgrammeEntrainement;
        string texte = searchSeanceEntry.Text?.Trim().ToLower() ?? "";

        var resultat = _toutesLesSeances.AsEnumerable();

        if (programmeSelectionne != null)
            resultat = resultat.Where(s => s.ProgrammeId == programmeSelectionne.Id);

        if (!string.IsNullOrWhiteSpace(texte))
            resultat = resultat.Where(s =>
                s.NomProgramme.ToLower().Contains(texte) ||
                s.Notes.ToLower().Contains(texte));

        var liste = resultat.OrderByDescending(s => s.DateSeance).ToList();

        seancesCollection.ItemsSource = liste;
        MettreAJourStatistiques(liste);
        ChargerGraphique(liste);
    }
}

public class BarreGraphique
{
    public string Titre { get; set; } = string.Empty;
    public double LargeurBarre { get; set; }
    public string ValeurTexte { get; set; } = string.Empty;
}