# Gruppen

> Fyll i det här innan ni börjar koda. Läraren använder filen för att veta vem som gjort vad.

## Grupp

- **Gruppnamn:** Drömtrion
- **Projekt:** Recept
- **Databas:** MongoDB (Atlas). Vi körde fildatabas i Inlämning 1 och uppgiften kräver en annan typ. MongoDB på Atlas valdes framför MongoDB i Docker för att slippa installera Docker.
- **Databastyp i Inlämning 1 (fil eller server, för varje person):** Oliver: SQLite (fildatabas), Daniella: och Filippa: SQLite (EF Core).
- **Gränssnitt:** Konsol

## Medlemmar

| Namn | Roll i gruppen | Ansvar i koden (vilka klasser/delar) |
| ---- | -------------- | ------------------------------------ |
| Oliver | Ansvarar för databasen och veckoplanen | `MongoContext`, repositories, `MealPlanService` |
| Daniella | Ansvarar för kategorier, veckogränser och uppstart| `ConnectionStringProvider`, `RepositoryFactory`, `DatabaseSeeder`, `Category`, `MongoCategoryRepository`, `CategoryService`, `CategoryLimitChecker`, `CategoryMenu`|
| Filippa | Ansvarar för Recept och kockar | `RecipeBuilder`, `RecipeCalculator`, `Recipe`, `Chef`, `Ingredient`, `RecipeMenu` |

## Vem gjorde vad

| Namn | Git-namn (`user.name`) | Ansvar i koden | Ansvar i dokument (README, GRANSKNINGSNOTIS, log) |
|------|------------------------|----------------|---------------------------------------------------|
| Oliver | `Oliver-agg` | `MongoContext`, `MongoRecipeRepository`, `MongoMealPlanRepository`, `MealPlanService` (veckoplan, inköpslista) | README (beskrivning, upplägg, UML, refactoring 1, tekniker), `BESLUT.md`, `peer_review_log.md` (P5, T1–T6) |
| Daniella | `DaniellaRush`| `ConnectionStringProvider`, `RepositoryFactory`, `DatabaseSeeder`, `MongoCategoryRepository`, `CategoryService`, `CategoryLimitChecker`, `CategoryMenu`| README: fält och data, designmönster, en refactoring-post och min rad i AI-deklarationen. `GRANSKNINGSNOTIS.md`|
| Filippa | `filippa-kolk` | `RecipeBuilder`, `RecipeCalculator`, kockval och `Chef` | README: gränssnittsplan, AI-deklaration, en refactoring-post. `peer_review_log.md`: ärenden och tester |

## Kanban

- **Verktyg:** GitHub Projects
- **Länk:** https://github.com/users/Oliver-agg/projects/3
- **Inbjudan till `marcusjobb` bekräftad:** [ ] ja

## Gruppregler

Skriv minst fem regler som ni faktiskt kommer att följa.

1. Hur ofta ni syncar (datum/tid): Vi håller kontakten i Discord hela tiden och säger till när vi pushar eller ändrar något som de andra behöver veta om. Alla kör `git pull` innan de börjar jobba.
2. Hur ni gör branch och merge (till exempel en branch per uppgift, och ingen push direkt på `main` utan att den andra läst): Vi jobbar direkt på `main` med små commits och pushar ofta. Varje fil har en ägare (se `BESLUT.md`), och man säger till ägaren innan man ändrar i någon annans fil. Vi kör `dotnet build` innan vi pushar och pushar aldrig kod som inte bygger. Ingen force-push.
3. Hur ni fördelar uppgifter (kanban, och en uppgift per person i taget): Arbetet är fördelat jämnt i kanban. En uppgift per person i taget. Den som tar ett kort sätter sig som assignee och flyttar det till In Progress.
4. Hur ni hanterar oenighet i kod (vem avgör, och vad gäller om ni inte blir överens): Vi tar det i Discord. Filens ägare har sista ordet om sin egen kod. Gäller det hela gruppen bestämmer vi tillsammans, och beslutet skrivs in i `BESLUT.md`.
5. Hur ni använder AI tillsammans (vad som får genereras, och hur ni granskar det): AI får användas till förklaringar, utkast till kod och felsökning. Alla ska förstå och kunna förklara koden de pushar, och testar den i programmet innan push. All AI-användning skrivs in i AI-deklarationen i README.
6. Databasen: Vi delar databasen i Atlas. Ingen raderar databasen eller collections utan att säga till i Discord först.

## Kanban-status vid inlämning

- Antal kort i Done:
- Antal kort kvar i Backlog:
