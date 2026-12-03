using CommunityToolkit.Mvvm.Input;
using RecipePlanner_Basis.Models;
using RecipePlanner_Basis.Resources.Strings;
using RecipePlanner_Basis.Services;
using System.Collections.ObjectModel;

namespace RecipePlanner_Basis.ViewModels
{
    public partial class ReceptenViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        private ObservableCollection<Recept> _recepten = new();
        private ObservableCollection<string> _categorieën = new();
        private string _zoekterm = string.Empty;
        private string? _geselecteerdeCategorie;

        public ObservableCollection<Recept> Recepten
        {
            get => _recepten;
            set => SetProperty(ref _recepten, value);
        }

        public ObservableCollection<string> Categorieën
        {
            get => _categorieën;
            set => SetProperty(ref _categorieën, value);
        }

        public string Zoekterm
        {
            get => _zoekterm;
            set { if (SetProperty(ref _zoekterm, value)) _ = LaadReceptenAsync(); }
        }

        public string? GeselecteerdeCategorie
        {
            get => _geselecteerdeCategorie;
            set { if (SetProperty(ref _geselecteerdeCategorie, value)) _ = LaadReceptenAsync(); }
        }

        public ReceptenViewModel(DatabaseService db)
        {
            _db = db;
            Title = AppResources.MijnRecepten;
        }

        [RelayCommand]
        public async Task LaadReceptenAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                List<Recept> lijst = !string.IsNullOrWhiteSpace(Zoekterm)
                    ? await _db.ZoekReceptenAsync(Zoekterm)
                    : !string.IsNullOrWhiteSpace(GeselecteerdeCategorie)
                        ? await _db.GetReceptenOpCategorieAsync(GeselecteerdeCategorie)
                        : await _db.GetReceptenAsync();

                Recepten = new ObservableCollection<Recept>(lijst);

                var cats = await _db.GetCategorieënAsync();
                Categorieën = new ObservableCollection<string>(cats);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task NaarDetailAsync(Recept recept)
        {
            if (recept is null) return;
            await Shell.Current.GoToAsync($"receptdetail?id={recept.Id}");
        }

        [RelayCommand]
        private async Task NaarAiChef() => await Shell.Current.GoToAsync("aichef");

        [RelayCommand]
        private async Task NieuwRecept() => await Shell.Current.GoToAsync("recepttoevoegen");

        [RelayCommand]
        private async Task VerwijderRecept(Recept recept)
        {
            if (recept is null) return;

            bool ok = await Shell.Current.DisplayAlert(
                AppResources.ReceptVerwijderenTitel,
                string.Format(AppResources.ReceptVerwijderenVraag, recept.Naam),
                AppResources.Verwijderen,
                AppResources.Annuleren);

            if (!ok) return;

            await _db.VerwijderReceptAsync(recept);
            Recepten.Remove(recept);
        }
    }
}
