using FitTrack.Models;
using FitTrack.Services;

namespace FitTrack.Views;

public partial class ProfilPage : ContentPage
{
    private readonly DatabaseService _database = new DatabaseService();
    private List<Utilisateur> _tousLesUtilisateurs = new();
    private Utilisateur? _utilisateurSelectionne;

    public ProfilPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _database.Init();
        await ChargerUtilisateurs();
    }

    private async Task ChargerUtilisateurs()
    {
        _tousLesUtilisateurs = await _database.GetUtilisateurs();
        var utilisateursTries = _tousLesUtilisateurs.OrderBy(u => u.Nom).ToList();
        utilisateursCollection.ItemsSource = utilisateursTries;
        MettreAJourStatistiques(utilisateursTries);
    }

    private void MettreAJourStatistiques(List<Utilisateur> utilisateurs)
    {
        int total = utilisateurs.Count;
        double poidsMoyen = total > 0 ? utilisateurs.Average(u => u.Poids) : 0;
        double ageMoyen = total > 0 ? utilisateurs.Average(u => u.Age) : 0;

        totalUtilisateursLabel.Text = $"👤 Total utilisateurs : {total}";
        poidsMoyenLabel.Text = $"⚖️ Poids moyen : {poidsMoyen:F1} kg";
        ageMoyenLabel.Text = $"🎂 Âge moyen : {ageMoyen:F1} ans";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string nom = nomEntry.Text?.Trim() ?? "";
        string objectif = objectifEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nom))
        {
            await DisplayAlert("Attention", "Veuillez entrer un nom.", "OK");
            return;
        }

        if (!int.TryParse(ageEntry.Text, out int age) || age <= 0 || age > 120)
        {
            await DisplayAlert("Attention", "Veuillez entrer un âge valide.", "OK");
            return;
        }

        if (!double.TryParse(poidsEntry.Text, out double poids) || poids <= 0 || poids > 500)
        {
            await DisplayAlert("Attention", "Veuillez entrer un poids valide.", "OK");
            return;
        }

        bool existe = _tousLesUtilisateurs.Any(u => u.Nom.Equals(nom, StringComparison.OrdinalIgnoreCase));
        if (existe)
        {
            await DisplayAlert("Attention", "Cet utilisateur existe déjà.", "OK");
            return;
        }

        var user = new Utilisateur
        {
            Nom = nom,
            Age = age,
            Poids = poids,
            Objectif = objectif
        };

        await _database.AddUtilisateur(user);
        await DisplayAlert("Succès", "Utilisateur ajouté !", "OK");
        ViderFormulaire();
        await ChargerUtilisateurs();
    }

    private async void OnModifierClicked(object sender, EventArgs e)
    {
        if (_utilisateurSelectionne == null)
        {
            await DisplayAlert("Attention", "Veuillez sélectionner un utilisateur.", "OK");
            return;
        }

        string nom = nomEntry.Text?.Trim() ?? "";
        string objectif = objectifEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nom))
        {
            await DisplayAlert("Attention", "Veuillez entrer un nom.", "OK");
            return;
        }

        if (!int.TryParse(ageEntry.Text, out int age) || age <= 0 || age > 120)
        {
            await DisplayAlert("Attention", "Veuillez entrer un âge valide.", "OK");
            return;
        }

        if (!double.TryParse(poidsEntry.Text, out double poids) || poids <= 0 || poids > 500)
        {
            await DisplayAlert("Attention", "Veuillez entrer un poids valide.", "OK");
            return;
        }

        _utilisateurSelectionne.Nom = nom;
        _utilisateurSelectionne.Age = age;
        _utilisateurSelectionne.Poids = poids;
        _utilisateurSelectionne.Objectif = objectif;

        await _database.UpdateUtilisateur(_utilisateurSelectionne);
        await DisplayAlert("Succès", "Utilisateur modifié !", "OK");
        ViderFormulaire();
        await ChargerUtilisateurs();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var user = button?.CommandParameter as Utilisateur;

        if (user != null)
        {
            bool confirm = await DisplayAlert("Confirmation",
                $"Supprimer cet utilisateur : {user.Nom} ?",
                "Oui", "Non");

            if (confirm)
            {
                await _database.DeleteUtilisateur(user);
                await ChargerUtilisateurs();
            }
        }
    }

    private void OnUtilisateurSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _utilisateurSelectionne = e.CurrentSelection.FirstOrDefault() as Utilisateur;

        if (_utilisateurSelectionne != null)
        {
            nomEntry.Text = _utilisateurSelectionne.Nom;
            ageEntry.Text = _utilisateurSelectionne.Age.ToString();
            poidsEntry.Text = _utilisateurSelectionne.Poids.ToString();
            objectifEntry.Text = _utilisateurSelectionne.Objectif;
        }
    }

    private void OnAnnulerSelectionClicked(object sender, EventArgs e)
    {
        _utilisateurSelectionne = null;
        utilisateursCollection.SelectedItem = null;
        ViderFormulaire();
    }

    private void ViderFormulaire()
    {
        nomEntry.Text = "";
        ageEntry.Text = "";
        poidsEntry.Text = "";
        objectifEntry.Text = "";
    }

    private void OnSearchUserTextChanged(object sender, TextChangedEventArgs e)
    {
        string texte = e.NewTextValue?.Trim().ToLower() ?? "";

        var resultat = _tousLesUtilisateurs
            .Where(u => u.Nom.ToLower().Contains(texte))
            .OrderBy(u => u.Nom)
            .ToList();

        utilisateursCollection.ItemsSource = resultat;
    }
}