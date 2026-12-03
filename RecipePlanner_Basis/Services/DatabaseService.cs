using SQLite;
using RecipePlanner_Basis.Models;

namespace RecipePlanner_Basis.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        private async Task Init()
        {
            if (_db is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "recepten.db3");

           
            //if (File.Exists(dbPath))
            //    File.Delete(dbPath);

            _db = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
            await _db.CreateTableAsync<Recept>();
            await SeedDataAsync();
        }

        // ── CRUD ────────────────────────────────────────────────────────────

        public async Task<List<Recept>> GetReceptenAsync()
        {
            await Init();
            return await _db!.Table<Recept>().ToListAsync();
        }

        public async Task<List<Recept>> ZoekReceptenAsync(string zoekterm)
        {
            await Init();
            var term = zoekterm.ToLower();
            var alle = await _db!.Table<Recept>().ToListAsync();
            return alle.Where(r =>
                r.Naam.ToLower().Contains(term) ||
                r.Categorie.ToLower().Contains(term) ||
                r.IngrediëntenRaw.ToLower().Contains(term) ||
                r.Beschrijving.ToLower().Contains(term))
                .ToList();
        }

        public async Task<List<Recept>> GetReceptenOpCategorieAsync(string categorie)
        {
            await Init();
            return await _db!.Table<Recept>()
                .Where(r => r.Categorie == categorie)
                .ToListAsync();
        }

        public async Task<List<string>> GetCategorieënAsync()
        {
            await Init();
            var alle = await _db!.Table<Recept>().ToListAsync();
            return alle
                .Select(r => r.Categorie)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public async Task<Recept?> GetReceptAsync(int id)
        {
            await Init();
            return await _db!.Table<Recept>().Where(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> SlaReceptOpAsync(Recept recept)
        {
            await Init();
            if (recept.Id == 0)
                return await _db!.InsertAsync(recept);
            else
                return await _db!.UpdateAsync(recept);
        }

        public async Task<int> VerwijderReceptAsync(Recept recept)
        {
            await Init();
            return await _db!.DeleteAsync(recept);
        }

        // ── Seed ────────────────────────────────────────────────────────────

        private async Task SeedDataAsync()
        {
            var count = await _db!.Table<Recept>().CountAsync();
            if (count > 0) return;

            var recepten = new List<Recept>
            {
                new Recept
                {
                    Naam = "Spaghetti Bolognese",
                    Categorie = "Pasta",
                    Beschrijving = "Klassieke Italiaanse pastasaus met gehakt.",
                    BereidingstijdMinuten = 45,
                    AantalPersonen = 4,
                    IngrediëntenRaw = "Spaghetti|400|g\nRundergehakt|500|g\nUi|1|stuk\nKnoflook|2|teentjes\nTomatenblokjes|400|g\nTomatenpuree|2|el\nOlijfolie|2|el\nItaliaansekruiden|1|tl\nZout||naar smaak\nPeper||naar smaak",
                    Bereidingswijze = "1. Kook de spaghetti al dente.\n2. Fruit de ui en knoflook in olie.\n3. Voeg het gehakt toe en bak rul.\n4. Roer tomatenpuree en tomatenblokjes erdoor.\n5. Laat 20 minuten sudderen op laag vuur.\n6. Breng op smaak met kruiden, zout en peper.\n7. Serveer over de pasta."
                },
                new Recept
                {
                    Naam = "Tomatensoep",
                    Categorie = "Soep",
                    Beschrijving = "Romige zelfgemaakte tomatensoep.",
                    BereidingstijdMinuten = 30,
                    AantalPersonen = 4,
                    IngrediëntenRaw = "Rijpe tomaten|1|kg\nUi|1|stuk\nKnoflook|2|teentjes\nGroentebouillon|500|ml\nRoomkaas|100|g\nBoter|1|el\nSuiker|1|tl\nBasilicum||naar smaak",
                    Bereidingswijze = "1. Snijd de tomaten en ui grof.\n2. Fruit de ui en knoflook in boter.\n3. Voeg tomaten en bouillon toe.\n4. Laat 20 min koken.\n5. Blend de soep glad.\n6. Roer de roomkaas erdoor.\n7. Breng op smaak met suiker en basilicum."
                },
                new Recept
                {
                    Naam = "Appeltaart",
                    Categorie = "Dessert",
                    Beschrijving = "Traditionele Hollandse appeltaart met kaneel.",
                    BereidingstijdMinuten = 90,
                    AantalPersonen = 8,
                    IngrediëntenRaw = "Bloem|300|g\nBoter|200|g\nSuiker|150|g\nEi|1|stuk\nAppels|5|stuk\nKaneel|2|tl\nRozijnen|75|g\nVanillesuiker|1|zakje\nBakpoeder|1|tl",
                    Bereidingswijze = "1. Meng bloem, suiker, bakpoeder en boter tot deeg.\n2. Voeg het ei toe en kneed goed.\n3. Schil en snijd de appels in stukken.\n4. Meng appels met kaneel, rozijnen en vanillesuiker.\n5. Bekleed een springvorm met ¾ van het deeg.\n6. Vul met het appelmengsel.\n7. Maak een rooster van het resterende deeg.\n8. Bak 60 minuten op 175°C."
                },
                new Recept
                {
                    Naam = "Caesar Salade",
                    Categorie = "Salade",
                    Beschrijving = "Frisse Caesar salade met krokante croutons.",
                    BereidingstijdMinuten = 20,
                    AantalPersonen = 2,
                    IngrediëntenRaw = "Romanosla|1|krop\nParmezaan|50|g\nCroutons|50|g\nKipfilet|200|g\nCaesardressing|4|el\nCitroensap|1|el",
                    Bereidingswijze = "1. Gril de kipfilet en snijd in reepjes.\n2. Scheur de sla in stukken.\n3. Meng sla met de dressing en citroensap.\n4. Verdeel over borden.\n5. Garneer met kip, Parmezaan en croutons."
                },
                new Recept
                {
                    Naam = "Pannenkoeken",
                    Categorie = "Ontbijt",
                    Beschrijving = "Luchtige pannenkoeken voor het hele gezin.",
                    BereidingstijdMinuten = 25,
                    AantalPersonen = 4,
                    IngrediëntenRaw = "Bloem|250|g\nMelk|500|ml\nEieren|2|stuk\nZout|1|snuf\nBoter||om te bakken",
                    Bereidingswijze = "1. Meng bloem, zout en eieren.\n2. Voeg geleidelijk de melk toe terwijl je roert.\n3. Laat het beslag 10 minuten rusten.\n4. Smelt boter in een koekenpan.\n5. Schep een pollepel beslag in de pan.\n6. Bak elke kant goudbruin.\n7. Serveer met stroop of suiker."
                }
            };

            await _db.InsertAllAsync(recepten);
        }
    }
}
