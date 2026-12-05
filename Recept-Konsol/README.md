# Recept, konsol

Ett färdigt konsolprogram för att hantera recept, ingredienser, kockar och kategorier samt planera veckans måltider och skapa inköpslistor. Programmet använder C# (.NET 10) och MongoDB.

## Så kör du

1. Sätt DB_CONNECTION med user-secrets (se nedan).
2. Kör: `dotnet run --project Recept-Konsol`

Vid första start skapar programmet databasen och seedar den, om den är tom.

## Connectionstring (user-secrets)

Connectionstringen sparas i en secrets-fil på din dator. Den ligger aldrig i koden eller i repot.

```bash
dotnet user-secrets set "DB_CONNECTION" "<din connectionstring>" --project Recept-Konsol
```

Kontrollera med `dotnet user-secrets list --project Recept-Konsol`. Kommandot visar värdet, så dela inte skärmbilden.
Programmet fungerar mot både MongoDB Atlas och en lokal MongoDB, till exempel i Docker. Det bygger och seedar hela databasen själv vid första start.

---


Ett hushåll sparar recept med ingredienser, planerar veckans måltider, får en inköpslista och får varning när en kategori används för ofta. Beställningen finns i uppgiftsdokumentet `bestallning_recept.md`.

## Menyval

```
Lista recept
Lägg till recept
Visa ett recept
Ta bort recept
Sök recept på ingrediens
Lägg till kock
Lista kockar
Visa recept för annat antal portioner
Kategorier och gränser
Veckoplan och inköpslista
Avsluta
```
Under Kategorier och gränser kan användaren:
```
Lista kategorier
Lägga till kategorier
Ta bort kategorier
Sätta en gräns per vecka
```
Under Veckoplan och inköpslista kan användaren:
```
Planera en måltid
Visa veckoplan
Visa inköpslista
```

## Modeller

Programmet använder följande modeller:

- Recipe: Id, Name, Servings, Ingredients, CategoryId, ChefId och Note.
- Ingredient: Name, Amount och Unit.
- Chef: Id och FirstName.
- Category: Id, Name och MaxPerWeek.
- PlannedMeal: Id, Date och RecipeId.
- CategoryWarning: Id, CategoryId, Year, Week och Level.
- Kockmodellen innehåller endast Id och FirstName eftersom förnamn räcker för programmets funktioner.

---

## Så är koden uppbyggd

Programmet kräver en MongoDB-databas. Anslutningen läses från user-secrets (se ovan).

| Mapp | Innehåll |
|------|----------|
| `UI/` | Menyer, användarinmatning och utskrifter i konsolen. |
| `Models/` | Modeller för recept, ingredienser, kockar, kategorier och veckoplanering. |
| `Services/` | Affärslogik, validering, beräkningar och tjänster som menyerna använder. |
| `Data/` | MongoDB-anslutning, repositories och seedning av exempeldata. |

`RepositoryFactory` skapar de objekt som behövs för att koppla ihop programmet med databasen. `MongoContext` hanterar anslutningen till MongoDB och delas av alla repositories.

`DatabaseSeeder` lägger in exempeldata vid första start, när databasen är tom.

Felaktig inmatning som upptäcks i våra services ger en `ArgumentException` med ett meddelande på svenska. Menyn visar meddelandet i stället för att programmet kraschar.

### Svenska namn i dokumentationen, engelska i koden

| Dokumentation | Koden |
|--------|-------|
| `Recept` | `Recipe` (`Id`, `Name`, `Servings`, `Ingredients`, `CategoryId`, `ChefId`, `Note`) |
| `Ingrediens` | `Ingredient` (`Name`, `Amount`, `Unit`) |
| `Kock` | `Chef` (`Id`, `FirstName`) |
| `Kategori` | `Category` (`Id`, `Name`, `MaxPerWeek`) |
| `Planerad måltid` | `PlannedMeal` (`Id`, `Date`, `RecipeId`) |
| `Kategorivarning` | `CategoryWarning` (`Id`, `CategoryId`, `Year`, `Week`, `Level`) |