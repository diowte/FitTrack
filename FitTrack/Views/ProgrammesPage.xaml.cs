using FitTrack.Models;
using FitTrack.Services;

namespace FitTrack.Views;

public partial class ProgrammesPage : ContentPage
{
    private readonly DatabaseService _database = new DatabaseService();
    private List<ProgrammeEntrainement> _tousLesProgrammes = new();
    private ProgrammeEntrainement? _programmeSelectionne;

    public ProgrammesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _database.Init();
        await ChargerProgrammes();
    }

    private async Task ChargerProgrammes()
    {
        _tousLesProgrammes = await _database.GetProgrammes();
        programmesCollection.ItemsSource = _tousLesProgrammes
            .OrderByDescending(p => p.DateCreation)
            .ToList();
    }

    private async void OnAjouterProgrammeClicked(object sender, EventArgs e)
    {
        string nom = nomEntry.Text?.Trim() ?? "";
        string description = descriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nom))
        {
            await DisplayAlert("Attention", "Veuillez entrer le nom du programme.", "OK");
            return;
        }

        bool existe = _tousLesProgrammes.Any(p => p.Nom.Equals(nom, StringComparison.OrdinalIgnoreCase));
        if (existe)
        {
            await DisplayAlert("Attention", "Ce programme existe déjà.", "OK");
            return;
        }

        var programme = new ProgrammeEntrainement
        {
            Nom = nom,
            Description = description,
            DateCreation = DateTime.Now
        };

        await _database.AddProgramme(programme);
        await DisplayAlert("Succès", "Programme ajouté !", "OK");
        ViderFormulaire();
        await ChargerProgrammes();
    }

    private async void OnModifierProgrammeClicked(object sender, EventArgs e)
    {
        if (_programmeSelectionne == null)
        {
            await DisplayAlert("Attention", "Veuillez sélectionner un programme.", "OK");
            return;
        }

        string nom = nomEntry.Text?.Trim() ?? "";
        string description = descriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nom))
        {
            await DisplayAlert("Attention", "Veuillez entrer le nom du programme.", "OK");
            return;
        }

        _programmeSelectionne.Nom = nom;
        _programmeSelectionne.Description = description;

        await _database.UpdateProgramme(_programmeSelectionne);
        await DisplayAlert("Succès", "Programme modifié !", "OK");
        ViderFormulaire();
        await ChargerProgrammes();
    }

    private async void OnDeleteProgrammeClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var programme = button?.CommandParameter as ProgrammeEntrainement;

        if (programme != null)
        {
            bool utilise = (await _database.GetSeances()).Any(s => s.ProgrammeId == programme.Id);
            if (utilise)
            {
                await DisplayAlert("Attention", "Ce programme est utilisé dans des séances. Suppression impossible.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Confirmation", "Supprimer ce programme ?", "Oui", "Non");
            if (confirm)
            {
                await _database.DeleteProgramme(programme);
                await ChargerProgrammes();
            }
        }
    }

    private void OnProgrammeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _programmeSelectionne = e.CurrentSelection.FirstOrDefault() as ProgrammeEntrainement;

        if (_programmeSelectionne != null)
        {
            nomEntry.Text = _programmeSelectionne.Nom;
            descriptionEditor.Text = _programmeSelectionne.Description;
        }
    }

    private void OnAnnulerSelectionClicked(object sender, EventArgs e)
    {
        _programmeSelectionne = null;
        programmesCollection.SelectedItem = null;
        ViderFormulaire();
    }

    private void ViderFormulaire()
    {
        nomEntry.Text = "";
        descriptionEditor.Text = "";
    }

    private void OnSearchProgrammeTextChanged(object sender, TextChangedEventArgs e)
    {
        string texte = e.NewTextValue?.Trim().ToLower() ?? "";

        var resultat = _tousLesProgrammes
            .Where(p => p.Nom.ToLower().Contains(texte))
            .OrderByDescending(p => p.DateCreation)
            .ToList();

        programmesCollection.ItemsSource = resultat;
    }
}