using System.Globalization;

namespace RecipePlanner_Basis
{
    public partial class App : Application
    {
        public App()
        {
            // Probeer meerdere bronnen voor de taal van het toestel
            var kandidaten = new[]
            {
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,   // UI taal (.NET)
                CultureInfo.CurrentCulture.TwoLetterISOLanguageName,     // Regio-taal
                CultureInfo.InstalledUICulture.TwoLetterISOLanguageName, // Geïnstalleerde OS-taal
            };

            var ondersteund = new[] { "nl", "en", "fr", "de", "es" };

            // Neem de eerste taal die we ondersteunen
            var gekozen = kandidaten
                .FirstOrDefault(t => ondersteund.Contains(t))
                ?? "nl";

            var cultuur = new CultureInfo(gekozen);
            CultureInfo.DefaultThreadCurrentCulture = cultuur;
            CultureInfo.DefaultThreadCurrentUICulture = cultuur;

            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
