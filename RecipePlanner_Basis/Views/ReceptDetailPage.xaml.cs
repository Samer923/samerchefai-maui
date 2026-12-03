using RecipePlanner_Basis.ViewModels;

namespace RecipePlanner_Basis.Views;

public partial class ReceptDetailPage : ContentPage
{
    public ReceptDetailPage(ReceptDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        this.TranslationY = 30;
        this.Opacity = 0;
        await Task.WhenAll(
            this.TranslateTo(0, 0, 300, Easing.CubicOut),
            this.FadeTo(1, 300));
    }

}
