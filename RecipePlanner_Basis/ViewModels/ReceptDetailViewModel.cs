using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner_Basis.Models;
using RecipePlanner_Basis.Resources.Strings;
using RecipePlanner_Basis.Services;

namespace RecipePlanner_Basis.ViewModels
{
    [QueryProperty(nameof(ReceptId), "id")]
    public partial class ReceptDetailViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _title = string.Empty;
        [ObservableProperty] private ObservableCollection<Ingrediënt> _ingrediënten = new();

        private Recept? _recept;
        public Recept? Recept
        {
            get => _recept;
            set
            {
                SetProperty(ref _recept, value);
                if (value is not null)
                {
                    Title = value.Naam;
                    Ingrediënten = new ObservableCollection<Ingrediënt>(value.Ingrediënten);
                }
            }
        }

        private int _receptId;
        public int ReceptId
        {
            get => _receptId;
            set { _receptId = value; _ = LaadReceptAsync(value); }
        }

        public ReceptDetailViewModel(DatabaseService db) => _db = db;

        private async Task LaadReceptAsync(int id)
        {
            IsBusy = true;
            try { Recept = await _db.GetReceptAsync(id); }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task Bewerk()
        {
            if (Recept is null) return;
            await Shell.Current.GoToAsync($"recepttoevoegen?id={Recept.Id}");
        }

        [RelayCommand]
        private async Task VoegToeAanBoodschappenlijst()
        {
            if (Recept is null) return;

            var idsRaw = Preferences.Get("boodschappenlijst_ids", string.Empty);
            var ids = string.IsNullOrEmpty(idsRaw)
                ? new List<int>()
                : idsRaw.Split(',').Select(int.Parse).ToList();

            if (ids.Contains(Recept.Id))
            {
                await Shell.Current.DisplayAlert(
                    AppResources.AlToegevoegtTitel,
                    string.Format(AppResources.AlToegevoegtBericht, Recept.Naam),
                    "OK");
                return;
            }

            ids.Add(Recept.Id);
            Preferences.Set("boodschappenlijst_ids", string.Join(',', ids));

            await Shell.Current.DisplayAlert(
                AppResources.ToegevoegtTitel,
                string.Format(AppResources.ToegevoegtBericht, Recept.Naam),
                "OK");
        }
    }
}
