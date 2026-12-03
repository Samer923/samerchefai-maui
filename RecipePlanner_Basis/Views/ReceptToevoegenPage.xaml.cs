using RecipePlanner_Basis.ViewModels;

namespace RecipePlanner_Basis.Views;

public partial class ReceptToevoegenPage : ContentPage
{
    public ReceptToevoegenPage(ReceptToevoegenViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        this.Opacity = 0;
        await this.FadeTo(1, 250);
    }
}
