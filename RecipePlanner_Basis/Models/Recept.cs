using SQLite;

namespace RecipePlanner_Basis.Models
{
    public class Recept
    {

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Naam { get; set; } = string.Empty;

        public string Categorie { get; set; } = string.Empty;

        public string Beschrijving { get; set; } = string.Empty;

        /// <summary>Bereiding in minuten</summary>
        public int BereidingstijdMinuten { get; set; }

        public int AantalPersonen { get; set; } = 4;

        /// <summary>Newline-gescheiden lijst van ingrediënten (naam|hoeveelheid|eenheid)</summary>
        public string IngrediëntenRaw { get; set; } = string.Empty;

        /// <summary>Stapsgewijze bereidingswijze</summary>
        public string Bereidingswijze { get; set; } = string.Empty;

        [Ignore]
        public List<Ingrediënt> Ingrediënten
        {
            get => ParseIngrediënten();
            set => IngrediëntenRaw = SerializeIngrediënten(value);
        }

        private List<Ingrediënt> ParseIngrediënten()
        {
            if (string.IsNullOrWhiteSpace(IngrediëntenRaw))
                return new List<Ingrediënt>();

            return IngrediëntenRaw
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line =>
                {
                    var parts = line.Split('|');
                    return new Ingrediënt
                    {
                        Naam = parts.Length > 0 ? parts[0] : string.Empty,
                        Hoeveelheid = parts.Length > 1 ? parts[1] : string.Empty,
                        Eenheid = parts.Length > 2 ? parts[2] : string.Empty
                    };
                })
                .ToList();
        }

        private static string SerializeIngrediënten(List<Ingrediënt> list) =>
            string.Join('\n', list.Select(i => $"{i.Naam}|{i.Hoeveelheid}|{i.Eenheid}"));

        [Ignore]
        public string CategorieLabel => string.IsNullOrWhiteSpace(Categorie) ? "Overig" : Categorie;

        [Ignore]
        public string BereidingstijdLabel =>
            BereidingstijdMinuten >= 60
                ? $"{BereidingstijdMinuten / 60}u {BereidingstijdMinuten % 60}min"
                : $"{BereidingstijdMinuten} min";
    }
}
