using RecipePlanner_Basis.ViewModels;

namespace RecipePlanner_Basis.Views;

public partial class ReceptenPage : ContentPage
{
    private readonly ReceptenViewModel _vm;

    public ReceptenPage(ReceptenViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LaadReceptenAsync();

        this.Opacity = 0;
        await this.FadeTo(1, 300);
    }
}
