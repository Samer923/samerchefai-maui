# SamerChefAI – receptenplanner met AI-chef (.NET MAUI)

App om recepten te beheren en een boodschappenlijst te maken, met een ingebouwde AI-kookassistent. Gemaakt voor het vak Mobiele apps aan UCLL en getest op de Android-emulator.

## Functies

- Receptenlijst met zoekbalk en categoriefilters
- Detailpagina per recept met ingrediënten
- Recept toevoegen met formulier, validatie en een dynamische ingrediëntenlijst
- Boodschappenlijst op basis van gekozen recepten, met afvinken
- **AI Chef Samer**: een chatbot die via een n8n-webhook een taalmodel aanspreekt en kookvragen beantwoordt
- Lichte en donkere modus, meertalige teksten

## Technologie

| Onderdeel | Gebruikt |
|---|---|
| Framework | .NET 9 MAUI (C#, XAML) |
| Architectuur | MVVM met CommunityToolkit.Mvvm, dependency injection, Shell-navigatie |
| Lokale databank | SQLite (sqlite-net-pcl) |
| AI | n8n-workflow met webhook, geheugen per sessie en een LLM-oproep |

## Structuur

```
RecipePlanner_Basis/
├── Models/        Recept, Ingrediënt, ChatBericht
├── Services/      DatabaseService (SQLite), N8NChefService (webhook naar de AI-chef)
├── ViewModels/    MVVM-logica per pagina
├── Views/         XAML-pagina's
└── Resources/     Stijlen en vertalingen
n8n/
└── ai-chef-workflow.json   De n8n-workflow achter de AI-chef (zonder API-sleutel)
```

## AI-chef zelf draaien

1. Importeer `n8n/ai-chef-workflow.json` in n8n.
2. Vul je eigen API-sleutel in op de plaats van `JOUW_ANTHROPIC_API_KEY`.
3. Zet de webhook-URL van jouw workflow in `Services/N8NChefService.cs`.

## Starten

Open `RecipePlanner_Basis.sln` in Visual Studio met de .NET MAUI-workload en start de app op een Android-emulator.
