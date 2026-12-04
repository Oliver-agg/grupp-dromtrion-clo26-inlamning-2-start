# Recept – grupp dromtrion

> Projektnamn: Recept (konsol)

Ett konsolprogram för att spara recept, planera veckans måltider och få en inköpslista. Byggt i C# (.NET 10) med MongoDB som databas, som grupparbete i kursen Fördjupad OOP (YRGO CLO26).

- Gruppen, medlemmar och regler: [GRUPP.md](GRUPP.md)
- Våra gemensamma beslut och vem som äger vilka filer: [BESLUT.md](BESLUT.md)
- Testning och problem vi löst: [peer_review_log.md](peer_review_log.md)

---

## Så kör du projektet

### 1. Databas

Programmet använder MongoDB, som är en databasserver. Vi har utvecklat mot **MongoDB Atlas** (gratisklustret M0), men programmet fungerar mot vilken MongoDB-server som helst, till exempel lokalt i Docker:

```bash
docker run -d -p 27017:27017 --name mongo mongo:latest
```

### 2. Connectionstring

Connectionstringen ligger aldrig i koden eller i repot. Programmet läser den från user-secrets med nyckeln `DB_CONNECTION`. Projektet har redan ett `UserSecretsId`, så `init` behövs inte:

```bash
dotnet user-secrets set "DB_CONNECTION" "<din connectionstring>" --project Recept-Konsol
```

Exempel på connectionstring:
- Lokalt i Docker: `mongodb://localhost:27017`
- Atlas: `mongodb+srv://<användare>:<lösenord>@<kluster>.mongodb.net/`

### 3. Starta programmet

```bash
dotnet run --project Recept-Konsol
```

Vid första start skapar programmet databasen `recept` och lägger in exempeldata om den är tom: de sex standardkategorierna, två exempelrecept och en kock. Ingen manuell uppsättning behövs.

Saknas connectionstringen, är den felskriven eller svarar inte databasen inom 5 sekunder, visas ett meddelande på svenska i stället för att programmet kraschar.

---

## Upplägg

- **Gränssnitt:** konsol
- **Databas:** MongoDB (databasserver), via paketet MongoDB.Driver
- **App:** Recept med ingredienser, kategori, kock och anteckning. Recepten kan räknas om till ett annat antal portioner och sökas på ingrediens. Kategorier har en valfri gräns per vecka, och användaren varnas vid 80 % och 100 % av gränsen. Veckoplanen räknar veckor från måndag till söndag, och inköpslistan summerar samma ingrediens med samma enhet till en rad.

## Gränssnittsplan

Programmet är ett konsolprogram med en huvudmeny och två "undermenyer". Varje val körs, och sedan visas menyn igen tills användaren väljer 0. Om något går fel inne i ett val (till exempel ogiltig inmatning) visar menyn ett meddelande och programmet fortsätter.

```mermaid
flowchart TD
    Start(["Programmet startar"]) --> Anslut{"Svarar databasen?"}
    Anslut -- "Nej" --> Fel["Meddelande på svenska, programmet avslutas"]
    Anslut -- "Ja" --> Huvud["Huvudmeny Recept"]
    Huvud --> Slut(["0. Avsluta"])

    subgraph Recept ["Recept"]
        V1["1. Lista recept"]
        V2["2. Lägg till recept"] --> K{"Finns det kockar?"}
        K -- "Nej" --> KV["Varning: lägg till en kock först"]
        K -- "Ja" --> KI["Namn, portioner, kategori, kock och anteckning"]
        KI --> ING["Ingredienser: mängd större än 0 och enhet ur listan"]
        ING --> SPARA["Receptet sparas"]
        V3["3. Visa ett recept"] --> V3a["Välj recept, visa ingredienser, kategori och kock"]
        V4["4. Ta bort recept"] --> V4a{"Bekräfta ta bort?"}
        V4a -- "Ja" --> V4b["Receptet tas bort"]
        V4a -- "Nej" --> V4c["Inget tas bort"]
        V5["5. Sök på ingrediens"] --> V5a["Visa recept som innehåller ingrediensen"]
        V8["8. Visa recept för annat antal portioner"] --> V8a["Välj recept och antal portioner, visa omräknade mängder"]
    end

    subgraph Kockar ["Kockar"]
        V6["6. Lägg till kock"] --> V6a["Skriv förnamn, kocken sparas"]
        V7["7. Lista kockar"]
    end

    subgraph Kat ["Kategorier och gränser"]
        V9["9. Kategorier och gränser"] --> C1["1. Lista kategorier"]
        V9 --> C2["2. Lägg till kategori"]
        V9 --> C3["3. Ta bort kategori, recepten flyttas till Övrigt"]
        V9 --> C4["4. Sätt gräns per vecka"]
    end

    subgraph Plan ["Veckoplan och inköpslista"]
        V10["10. Veckoplan och inköpslista"] --> P1["1. Planera en måltid: välj recept och datum, varning om kategorin används för ofta"]
        V10 --> P2["2. Visa veckoplan: välj år och vecka"]
        V10 --> P3["3. Visa inköpslista: välj år och vecka"]
    end

    Huvud --> V1
    Huvud --> V2
    Huvud --> V3
    Huvud --> V4
    Huvud --> V5
    Huvud --> V6
    Huvud --> V7
    Huvud --> V8
    Huvud --> V9
    Huvud --> V10
```

Kort förklaring: huvudmenyn visar alla funktioner. Val 2 kräver minst en kock, eftersom varje recept har en kock (beslut 4). Mängd och enhet kontrolleras av `RecipeBuilder`. Val 9 och 10 öppnar egna undermenyer, och 0 i en undermeny går tillbaka till huvudmenyn.


## UML-klassdiagram

```mermaid
classDiagram
    direction LR

    class Recipe {
        +int Id
        +string Name
        +int Servings
        +List~Ingredient~ Ingredients
        +int CategoryId
        +int ChefId
        +string Note
    }
    class Ingredient {
        +string Name
        +decimal Amount
        +string Unit
    }
    class Chef {
        +int Id
        +string FirstName
    }
    class Category {
        +int Id
        +string Name
        +int MaxPerWeek
    }
    class PlannedMeal {
        +int Id
        +DateOnly Date
        +int RecipeId
    }
    class CategoryWarning {
        +int Id
        +int CategoryId
        +int Year
        +int Week
        +int Level
    }
    class ShoppingListItem {
        +string Name
        +decimal Amount
        +string Unit
    }

    class IRecipeRepository {
        <<interface>>
        +GetAllRecipes() List~Recipe~
        +AddRecipe(recipe)
        +SearchByIngredient(name) List~Recipe~
        +MoveRecipesToCategory(from, to)
        +GetAllChefs() List~Chef~
        +AddChef(chef)
    }
    class ICategoryRepository {
        <<interface>>
        +GetAll() List~Category~
        +Add(category)
        +Update(category)
        +Delete(id)
    }
    class IMealPlanRepository {
        <<interface>>
        +GetPlannedMeals(from, to) List~PlannedMeal~
        +AddPlannedMeal(meal)
        +HasWarning(categoryId, year, week, level) bool
        +AddWarning(warning)
    }

    class MongoContext {
        +GetCollection(name)
        +GetNextId(counterName) int
    }
    class MongoRecipeRepository
    class MongoCategoryRepository
    class MongoMealPlanRepository

    class RepositoryFactory {
        <<static>>
        +Create() IRecipeRepository
        +CreateCategoryService() ICategoryService
        +CreateMealPlanRepository() IMealPlanRepository
        +CreateCategoryLimitChecker() ICategoryLimitChecker
    }

    class ICategoryLimitChecker {
        <<interface>>
        +CheckWarnings(date) List~string~
}

    class IMealPlanService {
        <<interface>>
        +PlanMeal(recipeId, date) List~string~
        +GetWeekPlan(year, week) List~PlannedMeal~
        +GetShoppingList(year, week) List~ShoppingListItem~
    }
    class ICategoryService {
        <<interface>>
        +GetAll() List~Category~
        +Add(name)
        +Delete(categoryId)
        +SetWeeklyLimit(categoryId, max)
    }
    class IRecipeCalculator {
        <<interface>>
        +ScaleIngredients(recipe, servings) List~Ingredient~
        +FormatAmount(amount, unit) string
    }
    class MealPlanService
    class CategoryService
    class RecipeCalculator
    class CategoryLimitChecker {
        +CheckWarnings(date) List~string~
    }
    class RecipeBuilder {
        +WithName(name) RecipeBuilder
        +WithIngredient(name, amount, unit) RecipeBuilder
        +Build() Recipe
    }

    Recipe "1" *-- "*" Ingredient : innehåller
    Recipe --> Category : CategoryId
    Recipe --> Chef : ChefId
    PlannedMeal --> Recipe : RecipeId
    CategoryWarning --> Category : CategoryId

    IRecipeRepository <|.. MongoRecipeRepository
    ICategoryRepository <|.. MongoCategoryRepository
    IMealPlanRepository <|.. MongoMealPlanRepository
    MongoRecipeRepository --> MongoContext
    MongoCategoryRepository --> MongoContext
    MongoMealPlanRepository --> MongoContext
    RepositoryFactory ..> MongoContext : skapar en gång

    IMealPlanService <|.. MealPlanService
    ICategoryService <|.. CategoryService
    IRecipeCalculator <|.. RecipeCalculator
    ICategoryLimitChecker <|.. CategoryLimitChecker
    MealPlanService --> IMealPlanRepository
    MealPlanService --> IRecipeRepository
    MealPlanService --> ICategoryLimitChecker
    CategoryService --> ICategoryRepository
    CategoryService --> IRecipeRepository
    CategoryLimitChecker --> IMealPlanRepository
    RecipeBuilder ..> Recipe : skapar
```

**Hur man läser diagrammet**

- **Klass:** en ruta. Överst står namnet, i mitten egenskaperna (data) och nederst metoderna (vad den kan göra). `+` betyder att något är publikt, alltså syns utanför klassen.
- **Interface:** en ruta märkt `<<interface>>`. Det är ett kontrakt som säger vilka metoder som måste finnas, men inte hur de fungerar.
- **Relationer:**
  - `Recipe *-- Ingredient` (fylld romb): **komposition**. Ingredienserna är en del av receptet och finns inte utan det. I MongoDB sparas de därför inuti receptdokumentet.
  - `Recipe --> Category` (pil): **association**. Receptet pekar på en kategori med ett nummer (`CategoryId`). Samma sak för kock, planerad måltid och varning.
  - `IRecipeRepository <|.. MongoRecipeRepository` (streckad linje med tom triangel): **implementation**. Klassen följer interfacet.
  - `..>` (streckad pil): **beroende**. Klassen skapar eller använder något tillfälligt, till exempel att `RecipeBuilder` skapar ett `Recipe`.

**Varför ser det ut så här?**

Programmet är uppdelat i lager, där varje lager bara pratar med lagret under via interface:

1. **UI** (menyerna, inte med i diagrammet för att hålla det läsbart) frågar användaren och visar resultatet.
2. **Services** innehåller reglerna: att en vecka börjar på måndag, att "Övrigt" inte kan tas bort, när en varning ska visas.
3. **Repositories** sparar och hämtar, utan regler. Varje del (recept, kategorier, veckoplan) har sitt eget interface, så att varje klass har ett ansvar (SRP).
4. **`MongoContext`** är den enda klassen som vet hur man ansluter till MongoDB. Alla repositories delar på den, så att anslutning och numrering bara finns på ett ställe (DRY).

`RepositoryFactory` (Factory) skapar allt som pratar med databasen, så att `Program.cs` inte behöver känna till MongoDB. `RecipeBuilder` (Builder) bygger recept steg för steg och kontrollerar reglerna på ett ställe. Eftersom services bara känner till interfacen skulle databasen kunna bytas ut utan att services eller menyer behöver ändras. `InMemoryRecipeRepository` är inte med, eftersom den bara används som källa för exempeldata.

## Refactoring-logg

Minst tre förbättringar i er egen kod, före och efter:

### 1. En gemensam databasanslutning (Oliver)

- **Problem:** `MongoRecipeRepository` och `MongoCategoryRepository` skapade var sin anslutning till MongoDB. Dessutom räknade de fram nästa id på olika sätt, och bara den ena kontrollerade att databasen svarade. Samma jobb fanns alltså på två ställen, och de betedde sig olika.
- **Före:** varje repository tog emot connectionstringen och skötte allt själv.
  ```csharp
  public MongoCategoryRepository(string connectionString)
  {
      var client = new MongoClient(connectionString);
      _categories = client.GetDatabase("recept").GetCollection<Category>("categories");
  }

  public void Add(Category category)
  {
      Category? last = _categories.Find(FilterDefinition<Category>.Empty)
          .SortByDescending(c => c.Id).Limit(1).FirstOrDefault();
      category.Id = (last?.Id ?? 0) + 1;
      _categories.InsertOne(category);
  }
  ```
- **Efter:** en ny klass, `MongoContext`, ansluter, kontrollerar att databasen svarar och delar ut nya id. `RepositoryFactory` skapar den en gång, och alla repositories tar emot den.
  ```csharp
  public MongoCategoryRepository(MongoContext context)
  {
      _context = context;
      _categories = context.GetCollection<Category>("categories");
  }

  public void Add(Category category)
  {
      category.Id = _context.GetNextId("categories");
      _categories.InsertOne(category);
  }
  ```
- **Varför blev det bättre?** Anslutningen och numreringen finns på ett ställe (DRY), och varje repository gör bara en sak, att spara och hämta (SRP). Alla repositories får samma felhantering när databasen inte svarar. Numreringen är också säkrare: det gamla sättet, att ta högsta id plus 1, kunde ge samma nummer två gånger om två personer lade till något samtidigt. `GetNextId` räknar upp i ett enda steg i databasen. Commit `0d281c5`.

### 2. En gemensam metod för att välja kategori och kock (DRY)
- **Problem:** `AskForCategoryId` och `AskForChefId` i `RecipeMenu` gjorde samma sak: skriva ut en numrerad lista och fråga tills användaren valde ett nummer som finns. Bara texterna skilde. Samma kod fanns alltså på två ställen, och en ändring av hur valet fungerar måste göras två gånger (DRY).

- **Före:**
  
```csharp
private int AskForCategoryId()
{
    List<Category> categories = _categories.GetAll();

    Console.WriteLine();
    Console.WriteLine("Välj kategori: ");

    foreach (Category category in categories)
    {
        Console.WriteLine($"{category.Id} - {category.Name}");
    }

    while (true)
    {
        int id = ConsoleInput.ReadInt("Kategorins nummer", min: 1);
        if (categories.Any(c => c.Id == id))
        {
            return id;
        }

        ConsoleInput.WriteWarning($"Det finns ingen kategori med nummer {id}.");
    }
}

private static int AskForChefId(List<Chef> chefs)
{
    Console.WriteLine();
    Console.WriteLine("Välj kock: ");

    foreach (Chef chef in chefs)
    {
        Console.WriteLine($"{chef.Id} - {chef.FirstName}");
    }

    while (true)
    {
        int id = ConsoleInput.ReadInt("Kockens nummer", min: 1);
        if (chefs.Any(c => c.Id == id))
        {
            return id;
        }

        ConsoleInput.WriteWarning($"Det finns ingen kock med nummer {id}.");
    }
}
```

- **Efter:**

```csharp
private int AskForCategoryId() =>
    AskForChoice("Välj kategori:", "Kategorins nummer", "kategori",
        _categories.GetAll().Select(c => (Id: c.Id, Name: c.Name)).ToList());

private static int AskForChefId(List<Chef> chefs) =>
    AskForChoice("Välj kock:", "Kockens nummer", "kock",
        chefs.Select(c => (Id: c.Id, Name: c.FirstName)).ToList());

// Visar ett numrerat urval och frågar tills användaren väljer ett nummer som finns.
private static int AskForChoice(string heading, string prompt, string noun, List<(int Id, string Name)> options)
{
    Console.WriteLine();
    Console.WriteLine(heading);
    foreach ((int id, string name) in options)
    {
        Console.WriteLine($"{id} - {name}");
    }

    while (true)
    {
        int chosen = ConsoleInput.ReadInt(prompt, min: 1);
        if (options.Any(o => o.Id == chosen))
        {
            return chosen;
        }

        ConsoleInput.WriteWarning($"Det finns ingen {noun} med nummer {chosen}.");
    }
}
```

- **Varför blev det bättre?** Loopen finns nu på ett enda ställe istället för två, så en ändring görs en gång. De två metoderna som anropas från `AddRecipe` är bara en rad var, och att lägga till ett nytt val (t ex att välja måltidstyp) kräver bara ett anrop till `AskForChoice`. Felmeddelandena byggs på ett ställe och blir likadana. Beteendet för användaren är oförändrat. 

### 3. Färre databasanrop i CategoryLimitChecker (effektivitet)

- **Problem:** `CheckWarnings` hämtade varje planerad måltids recept (`GetRecipe`) en gång för varje kategori med gräns. Med k kategorier   med gräns och m måltider i veckan blev det k*m anrop i databasen varje gång en måltid planerades, trots att svaret för en måltid alltid är detsamma.

- **Före:** 
```csharp
// Hämta veckans planerade måltider.
List<PlannedMeal> plannedMeals = _mealPlans.GetPlannedMeals(monday, sunday);

// Kontrollera alla kategorier som har en veckogräns.
foreach (Category category in _categories.GetAll())
{
    if (category.MaxPerWeek is not int limit)
    {
        continue;
    }

    // Räkna hur många planerade recept som tillhör kategorin.
    int count = plannedMeals.Count(meal => _recipes.GetRecipe(meal.RecipeId)?.CategoryId == category.Id);

    // ...
}
```

- **Efter:**

```csharp
// Hämta veckans planerade måltider.
List<PlannedMeal> plannedMeals = _mealPlans.GetPlannedMeals(monday, sunday);

// Slår upp varje måltids kategori en gång, i stället för en gång per kategori.
List<int> mealCategoryIds = plannedMeals
    .Select(meal => _recipes.GetRecipe(meal.RecipeId)?.CategoryId ?? -1)
    .ToList();

// Kontrollera alla kategorier som har en veckogräns.
foreach (Category category in _categories.GetAll())
{
    if (category.MaxPerWeek is not int limit)
    {
        continue;
    }

    // Räkna hur många planerade recept som tillhör kategorin.
    int count = mealCategoryIds.Count(id => id == category.Id);

    // ...
}
```

- **Varför det blev bättre?** Varje måltids recept hämtas nu en gång, oavsett hur många kategorier som har en gräns. Programmet svarar snabbare mot Atlas, och raden som räknar blir kortare och lättare att läsa. En måltid vars recept har tagits bort får kategori -1 och räknas till ingen kategori, precis som förut. Beteendet för användaren är oförändrat; samma varningar visas vid samma tillfällen. Commit `f0c36b1`

## Fält och data

Vi har gått igenom varje fält i datamodellen. Vi behåller det programmet behöver och har tagit bort resten, både ur koden och ur databasen. Det enda fältet som är en personuppgift är kockens förnamn. Vi sparar inga andra uppgifter om personer (dataminimering). 

Ändamålet är att visa vem som skapat ett recept och då räcker det med ett förnamn. Fälten för kocken kom från beställarens gamla Excel-ark. Vi tog bort allt utom förnamn, både ur koden och ur databasen (de gamla kockarna i Atlas tömdes).

| Entitet | Fält | Behålls / tas bort | Motivering |
|---------|------|--------------------|------------|
| Recipe | Id | Behålls | Menyerna frågar efter receptets nummer. Numret räknas upp i databasen (beslut 2). |
| Recipe | Name | Behålls | Receptet måste kunna kännas igen i listor och sökningar. Får inte vara tomt. |
| Recipe | Servings | Behålls | Behövs för att räkna om mängderna till ett annat antal portioner. Minst 1. |
| Recipe | Ingredients | Behålls | Receptets innehåll. Sparas inuti receptet, eftersom en ingrediens inte finns utan sitt recept. |
| Recipe | CategoryId | Behålls | Krävs av beställningen. Behövs för veckogränsen per kategori. |
| Recipe | ChefId | Behålls | Beställningen säger att programmet ska visa vem som skapat receptet. Kontrolleras i `RecipeBuilder`. |
| Recipe | Note | Behålls (valfri) | Beställningen kräver en valfri anteckning. Tom text betyder ingen anteckning. |
| Ingredient | Name | Behålls | Behövs för visning, sökning och för att summera inköpslistan. |
| Ingredient | Amount | Behålls | Mängden räknas om vid andra portioner och summeras i inköpslistan. Måste vara större än 0. |
| Ingredient | Unit | Behålls | Väljs ur en fast lista (dl, l, msk, tsk, krm, g, kg, st), så att inköpslistan kan summera samma ingrediens. |
| Ingredient | Id | Läggs inte till | Ingrediensen ligger inuti receptdokumentet och hittas aldrig på egen hand. Ett eget id behövs bara i en relationsdatabas. |
| Chef | Id | Behålls | Receptet pekar på kocken med ChefId. |
| Chef | FirstName | Behålls | Beställningen säger att förnamn räcker. |
| Chef | LastName | Tas bort | Beställningen säger att förnamn räcker. Ett efternamn tillsammans med förnamnet gör personen lättare att identifiera, och programmet behöver inte veta det. |
| Chef | BirthDate | Tas bort | Programmet använder inte födelsedatum. Det är en personuppgift som kan identifiera en person, och det finns inget ändamål som kräver den (dataminimering). |
| Chef | HairColor | Tas bort | Har ingen koppling till recept eller veckoplan. Uppgifter om utseende sparas inte utan ändamål. |
| Chef | HeightCm | Tas bort | Har ingen koppling till något i programmet. En kroppsuppgift som inte behövs ska inte sparas. |
| Chef | Religion | Tas bort | Religion är en känslig personuppgift (särskild kategori i GDPR) och har ingen koppling till recept. Den ska inte samlas in alls. |
| Category | Id | Behålls | Receptets CategoryId och veckovarningarna pekar på kategorin. |
| Category | Name | Behålls | Visas för användaren. Får inte vara tomt eller finnas två gånger. |
| Category | MaxPerWeek | Behålls (valfri) | Gränsen per vecka. Tom betyder ingen gräns. |
| PlannedMeal | Id | Behålls | Gör att en planerad måltid kan hittas och tas bort. |
| PlannedMeal | Date | Behålls | Måltidens dag. Veckan räknas fram ur datumet (måndag till söndag), så ingen separat veckokolumn sparas. |
| PlannedMeal | RecipeId | Behålls | Pekar på receptet. Vi kopierar inte receptets data, så ändringar i receptet syns i planen. |
| CategoryWarning | Id | Behålls | Identifierar den sparade varningen. |
| CategoryWarning | CategoryId, Year, Week, Level | Behålls | Så att samma varning (80 eller 100 %) inte visas igen samma vecka, inte ens efter omstart |
| ShoppingListItem | Name, Amount, Unit | Sparas inte | Inköpslistan räknas fram ur veckoplanen varje gång, så den visar alltid aktuell data. Vi lagrar alltså ingen dubblett. |

## Designmönster

| Mönster | Var i koden | Varför |
|---------|-------------|--------|
| Factory | `RepositoryFactory` (`Services/RepositoryFactory.cs`) | Skapar repositories, tjänster och `CategoryLimitChecker`, och delar en enda `MongoContext` mellan dem. `Program.cs` behöver inte känna till MongoDB och kan inte skapa en felaktig anslutning. |
| Builder | `RecipeBuilder` (`Services/RecipeBuilder.cs`) | Bygger ett recept steg för steg. Ett recept har många fält och ingredienser, och alla regler (namn, portioner, kategori, kock, mängd och enhet) kontrolleras på ett ställe. Används både av menyn och av `DatabaseSeeder`. |
| Repository | `IRecipeRepository`, `ICategoryRepository`, `IMealPlanRepository` och deras Mongo-klasser | Skiljer lagring från regler. Services och menyer känner bara till interfacen, så databasen kan bytas utan att de ändras. |

Mönster vi valt bort: **Observer.** Varningarna vid 80 % och 100 % kontrolleras med ett enkelt anrop i `PlanMeal` till `CategoryLimitChecker`. Det finns bara en lyssnare, och Observer hade lagt till prenumeranter och händelser som ingen behöver.

## Granskning

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)

## AI-deklaration

AI-stöd ska deklareras. Fyll i tabellen, och skriv vad ni själva granskat och ändrat.

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |
|---------|-----------------------|---------------------|-------------------------------|
| Claude (Oliver) | Förklaringar av MongoDB, user-secrets, Repository och Factory. Utkast till kod. Felsökning av byggfel och anslutningsfel. Planering och uppdelning av arbetet (BESLUT.md, Kanban). Utkast till README-text och testlogg. | `Data/MongoContext.cs`, `Data/MongoRecipeRepository.cs`, `Data/MongoMealPlanRepository.cs`, `Services/MealPlanService.cs`, `Services/IMealPlanRepository.cs`, `Models/CategoryWarning.cs`, `Program.cs`, `UI/MealPlanMenu.cs` (kontroll av recept), städning i `Services/RecipeBuilder.cs` och `UI/RecipeMenu.cs`, `BESLUT.md`, README (hans delar), `peer_review_log.md` | Testade varje del i programmet innan push (veckoplan, inköpslista, felmeddelanden). Upptäckte själv att varningen för okänt recept kom först efter datumet och flyttade kontroller i menyn. Testerna visade att 2026 har 53 veckor, så testet ändrades. Rättade fel när koden hamnde i fel fil (`IMealPlanService.cs`). |
| Claude (Filippa) | Förklaring av stegen och av designmönstret Builder. Utkast till kod. Utkast till gränssnittsplanen (Mermaid) i README. Felsökning av byggfel och av anslutningen till Atlas. Genomgång av min kod mot SRP, DRY, KISS och YAGNI, med förslag på rättelser. Hjälp att formulera loggposter i `peer_review_log.md`. | `Services/RecipeBuilder.cs`, `Models/Chef.cs`, `UI/RecipeMenu.cs`, `Services/InMemoryRecipeRepository.cs` (exempelkocken), `Services/RecipeCalculator.cs`, README (gränssnittsplan), `peer_review_log.md` | Koden skrevs på egen hand, körde bygget och rättade felen som uppstod (t ex `interface` i stället för `int`, en felplacerad klammer, en saknad parentes och stavfel). Jag testade menyval 2, 3, 6, 7 och 8 mot databasen, felsökte anslutningen (connectionstring, databasanvändare) och tömde de gamla kockarna i Atlas. Jag bestämde själv vilka kodstädningsförslag jag tog in och gjorde varje rättelse som en egen commit.|
| Claude (Daniella) | Förklaringar av MongoDB Atlas, user-secrets och stegen. Hjälp med felsökning av byggfel samt utkast till kod| `Data/ConnectionStringProvider.cs`, `Services/RepositoryFactory.cs`, `Data/DatabaseSeeder.cs`, `Data/MongoCategoryRepository.cs`, `Services/ICategoryRepository.cs`, `Services/CategoryService.cs`, `Services/CategoryLimitChecker.cs`, `Models/Category.cs`, `UI/CategoryMenu.cs`, `Program.cs`, README | Skrev in, byggde och felsökte min kod själv, och gick igenom varje del så att jag förstod den. Rättade felen som uppstod, exempelvis en felplacerad kodrad i kategorimenyn, något felstavat klassnamn, ett omvänt villkor i seeden (som gjorde att en tom databas aldrig fylldes). Anpassade varningstexterna efter beställningen (80 % och 100 %). Jag bestämde själv vad som skulle implementeras av eventuella AI-förslag och hur de skulle implementeras. |


## Tekniker

- C# / .NET 10
- MongoDB.Driver 3.14.1 – kopplingen till MongoDB
- Microsoft.Extensions.Configuration.UserSecrets 11.0.0 – läser `DB_CONNECTION` från user-secrets
- Microsoft.Extensions.Configuration.EnvironmentVariables 11.0.0 – läser `DB_CONNECTION` från en miljövariabel
- MongoDB Atlas (M0) under utvecklingen
