using RecipePlanner_Basis.ViewModels;

namespace RecipePlanner_Basis.Views;

public partial class BoodschappenlijstPage : ContentPage
{
    private readonly BoodschappenlijstViewModel _vm;

    public BoodschappenlijstPage(BoodschappenlijstViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LaadAsync();
        this.Opacity = 0;
        await this.FadeTo(1, 250);
    }
}
