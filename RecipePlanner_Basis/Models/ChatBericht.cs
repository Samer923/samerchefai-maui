namespace RecipePlanner_Basis.Models
{

    public class ChatBericht
    {
        public string Tekst { get; set; } = string.Empty;
        public bool IsVanGebruiker { get; set; }
        public DateTime Tijdstip { get; set; } = DateTime.Now;

       
        public string TijdstipLabel => Tijdstip.ToString("HH:mm");
        public LayoutOptions Uitlijning => IsVanGebruiker ? LayoutOptions.End : LayoutOptions.Start;
        public Color AchtergrondKleur => IsVanGebruiker
            ? Color.FromArgb("#6750A4")  
            : Color.FromArgb("#F3EDF7"); 
        public Color TekstKleur => IsVanGebruiker
            ? Colors.White
            : Color.FromArgb("#1C1B1F");
    }
}
