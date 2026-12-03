using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner_Basis.Models;
using RecipePlanner_Basis.Resources.Strings;
using RecipePlanner_Basis.Services;

namespace RecipePlanner_Basis.ViewModels
{
    [QueryProperty(nameof(ReceptId), "id")]
    public partial class ReceptToevoegenViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _title = AppResources.NieuwRecept;
        [ObservableProperty] private string _naam = string.Empty;
        [ObservableProperty] private string _categorie = string.Empty;
        [ObservableProperty] private string _beschrijving = string.Empty;
        [ObservableProperty] private int _bereidingstijdMinuten = 0;
        [ObservableProperty] private int _aantalPersonen = 4;
        [ObservableProperty] private string _bereidingswijze = string.Empty;
        [ObservableProperty] private ObservableCollection<Ingrediënt> _ingrediënten = new();
        [ObservableProperty] private string _nieuwIngNaam = string.Empty;
        [ObservableProperty] private string _nieuwIngHoeveelheid = string.Empty;
        [ObservableProperty] private string _nieuwIngEenheid = string.Empty;

        public List<string> Categorieën { get; } = new()
        {
            "Ontbijt", "Lunch", "Diner", "Soep", "Salade",
            "Pasta", "Vlees", "Vis", "Vegetarisch", "Dessert", "Snack", "Overig"
        };

        public ReceptToevoegenViewModel(DatabaseService db) => _db = db;

        private int _receptId;
        public int ReceptId
        {
            get => _receptId;
            set
            {
                _receptId = value;
                Title = value > 0 ? AppResources.ReceptBewerken : AppResources.NieuwRecept;
                if (value > 0) _ = LaadReceptAsync(value);
            }
        }

        private async Task LaadReceptAsync(int id)
        {
            IsBusy = true;
            try
            {
                var r = await _db.GetReceptAsync(id);
                if (r is null) return;
                Naam = r.Naam;
                Categorie = r.Categorie;
                Beschrijving = r.Beschrijving;
                BereidingstijdMinuten = r.BereidingstijdMinuten;
                AantalPersonen = r.AantalPersonen;
                Bereidingswijze = r.Bereidingswijze;
                Ingrediënten = new ObservableCollection<Ingrediënt>(r.Ingrediënten);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private void VoegIngredientToe()
        {
            if (string.IsNullOrWhiteSpace(NieuwIngNaam)) return;
            Ingrediënten.Add(new Ingrediënt
            {
                Naam = NieuwIngNaam,
                Hoeveelheid = NieuwIngHoeveelheid,
                Eenheid = NieuwIngEenheid
            });
            NieuwIngNaam = string.Empty;
            NieuwIngHoeveelheid = string.Empty;
            NieuwIngEenheid = string.Empty;
        }

        [RelayCommand]
        private void VerwijderIngredient(Ingrediënt ing)
        {
            if (ing is not null) Ingrediënten.Remove(ing);
        }

        [RelayCommand]
        private async Task Annuleren() => await Shell.Current.GoToAsync("..");

        [RelayCommand]
        private async Task Opslaan()
        {
            if (string.IsNullOrWhiteSpace(Naam))
            {
                await Shell.Current.DisplayAlert(
                    AppResources.NaamVerplichtTitel,
                    AppResources.NaamVerplichtBericht,
                    "OK");
                return;
            }

            IsBusy = true;
            try
            {
                var recept = new Recept
                {
                    Id = _receptId,
                    Naam = Naam,
                    Categorie = Categorie,
                    Beschrijving = Beschrijving,
                    BereidingstijdMinuten = BereidingstijdMinuten,
                    AantalPersonen = AantalPersonen,
                    Bereidingswijze = Bereidingswijze
                };
                recept.Ingrediënten = Ingrediënten.ToList();
                await _db.SlaReceptOpAsync(recept);
                await Shell.Current.GoToAsync("..");
            }
            finally { IsBusy = false; }
        }
    }
}
