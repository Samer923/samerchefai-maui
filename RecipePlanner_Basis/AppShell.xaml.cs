using RecipePlanner_Basis.Services;
using RecipePlanner_Basis.Views;

namespace RecipePlanner_Basis
{
    public partial class AppShell : Shell
    {


        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("receptdetail", typeof(ReceptDetailPage));
            Routing.RegisterRoute("recepttoevoegen", typeof(ReceptToevoegenPage));
            Routing.RegisterRoute("aichef", typeof(AiChefPage));


            ActualiseerdThemaKnop();
           
        }

        // ── Thema ─────────────────────────────────────────────────────────
        private void OnThemaToggle(object sender, EventArgs e)
        {
            Application.Current!.UserAppTheme =
                Application.Current.UserAppTheme == AppTheme.Dark
                    ? AppTheme.Light
                    : AppTheme.Dark;
            ActualiseerdThemaKnop();
        }

        private void ActualiseerdThemaKnop()
        {
            ThemaKnop.Text = Application.Current!.UserAppTheme == AppTheme.Dark ? "☀️" : "🌙";
        }

    



    }
}
