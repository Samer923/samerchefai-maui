using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner_Basis.Models;
using RecipePlanner_Basis.Resources.Strings;
using RecipePlanner_Basis.Services;

namespace RecipePlanner_Basis.ViewModels
{
    public partial class BoodschappenlijstViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _title = AppResources.TabBoodschappen;
        [ObservableProperty] private ObservableCollection<BoodschapItem> _items = new();
        [ObservableProperty] private ObservableCollection<string> _geselecteerdeRecepten = new();

        public BoodschappenlijstViewModel(DatabaseService db) => _db = db;

        public async Task LaadAsync()
        {
            IsBusy = true;
            try
            {
                var idsRaw = Preferences.Get("boodschappenlijst_ids", string.Empty);
                if (string.IsNullOrEmpty(idsRaw))
                {
                    Items = new ObservableCollection<BoodschapItem>();
                    GeselecteerdeRecepten = new ObservableCollection<string>();
                    return;
                }

                var ids = idsRaw.Split(',').Select(int.Parse).ToList();
                var combined = new Dictionary<string, BoodschapItem>(StringComparer.OrdinalIgnoreCase);
                var namen = new List<string>();

                foreach (var id in ids)
                {
                    var recept = await _db.GetReceptAsync(id);
                    if (recept is null) continue;
                    namen.Add(recept.Naam);

                    foreach (var ing in recept.Ingrediënten)
                    {
                        var sleutel = ing.Naam.ToLower();
                        if (combined.TryGetValue(sleutel, out var bestaand))
                            bestaand.Recepten += $", {recept.Naam}";
                        else
                            combined[sleutel] = new BoodschapItem
                            {
                                Naam = ing.Naam,
                                Hoeveelheid = $"{ing.Hoeveelheid} {ing.Eenheid}".Trim(),
                                Recepten = recept.Naam
                            };
                    }
                }

                Items = new ObservableCollection<BoodschapItem>(combined.Values.OrderBy(i => i.Naam));
                GeselecteerdeRecepten = new ObservableCollection<string>(namen);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand] private async Task Laad() => await LaadAsync();

        [RelayCommand]
        private async Task WisLijst()
        {
            if (Items.Count == 0) return;

            bool ok = await Shell.Current.DisplayAlert(
                AppResources.LijstWissenTitel,
                AppResources.LijstWissenVraag,
                AppResources.Wissen,
                AppResources.Annuleren);

            if (!ok) return;

            Preferences.Remove("boodschappenlijst_ids");
            Items = new ObservableCollection<BoodschapItem>();
            GeselecteerdeRecepten = new ObservableCollection<string>();
        }

        [RelayCommand]
        private void ToggleAfgevinkt(BoodschapItem item)
        {
            if (item is not null) item.IsAfgevinkt = !item.IsAfgevinkt;
        }

        [RelayCommand]
        private void VerwijderItem(BoodschapItem item)
        {
            if (item is not null) Items.Remove(item);
        }

        [RelayCommand]
        private async Task VoegHandmatigToe()
        {
            var naam = await Shell.Current.DisplayPromptAsync(
                AppResources.BoodschapToevoegenTitel,
                AppResources.BoodschapNaamVraag,
                accept: AppResources.Volgende,
                cancel: AppResources.Annuleren,
                placeholder: AppResources.BoodschapNaamPlaceholder);

            if (string.IsNullOrWhiteSpace(naam)) return;

            var hoeveelheid = await Shell.Current.DisplayPromptAsync(
                AppResources.BoodschapToevoegenTitel,
                AppResources.BoodschapHoeveelheidVraag,
                accept: AppResources.Toevoegen,
                cancel: AppResources.Overslaan,
                placeholder: AppResources.BoodschapHoeveelheidPlaceholder);

            var nieuw = new BoodschapItem
            {
                Naam = naam.Trim(),
                Hoeveelheid = hoeveelheid?.Trim() ?? string.Empty,
                Recepten = AppResources.HandmatigToegevoegd
            };

            var idx = Items
                .TakeWhile(i => string.Compare(i.Naam, nieuw.Naam, StringComparison.OrdinalIgnoreCase) < 0)
                .Count();

            Items.Insert(idx, nieuw);
        }
    }

    public partial class BoodschapItem : ObservableObject
    {
        public string Naam { get; set; } = string.Empty;
        public string Hoeveelheid { get; set; } = string.Empty;
        public string Recepten { get; set; } = string.Empty;

        [ObservableProperty] private bool _isAfgevinkt;
    }
}
