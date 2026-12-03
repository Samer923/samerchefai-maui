using RecipePlanner_Basis.ViewModels;

namespace RecipePlanner_Basis.Views
{
    public partial class AiChefPage : ContentPage
    {
        private readonly AiChefViewModel _vm;

        public AiChefPage(AiChefViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            
            BindingContext = vm;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (_vm.Berichten.Count > 0)
                BerichtenLijst.ScrollTo(_vm.Berichten[^1], ScrollToPosition.End, animate: false);
        }
    }
}