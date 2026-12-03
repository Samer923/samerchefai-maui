using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner_Basis.Models;
using RecipePlanner_Basis.Resources.Strings;
using RecipePlanner_Basis.Services;

namespace RecipePlanner_Basis.ViewModels
{

    public partial class AiChefViewModel : BaseViewModel
    {
        private readonly N8NChefService _chefService;
        private readonly string _sessieid = Guid.NewGuid().ToString();

        [ObservableProperty] private ObservableCollection<ChatBericht> _berichten = new();
        [ObservableProperty] private string _invoerTekst = string.Empty;
        [ObservableProperty] private bool _isAanHetTypen;

        public AiChefViewModel(N8NChefService chefService)
        {
            _chefService = chefService;
            Title = AppResources.AiChefTitel;

            Berichten.Add(new ChatBericht
            {
                Tekst = AppResources.Welkomstbericht,
                IsVanGebruiker = false
            });
        }

        [RelayCommand]
        private async Task StuurBericht()
        {
            var tekst = InvoerTekst.Trim();
            if (string.IsNullOrWhiteSpace(tekst) || IsBusy) return;

            Berichten.Add(new ChatBericht { Tekst = tekst, IsVanGebruiker = true });
            InvoerTekst = string.Empty;
            IsBusy = true;
            IsAanHetTypen = true;

            try
            {
                var antwoord = await _chefService.StuurBerichtAsync(tekst, _sessieid);
                Berichten.Add(new ChatBericht { Tekst = antwoord, IsVanGebruiker = false });
            }
            catch (Exception ex)
            {
                Berichten.Add(new ChatBericht
                {
                    Tekst = $"{AppResources.AiChefNietBereikbaar}\n({ex.Message})",
                    IsVanGebruiker = false
                });
            }
            finally
            {
                IsBusy = false;
                IsAanHetTypen = false;
            }
        }

        [RelayCommand]
        private void WisGesprek()
        {
            Berichten.Clear();
            Berichten.Add(new ChatBericht
            {
                Tekst = AppResources.AiChefGewist,
                IsVanGebruiker = false
            });
        }
    }
}
