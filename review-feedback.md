# Peer review

**Reviewed by:** Marcus Medina (MM), som granskare i stället för en annan grupp
**Approved by:** Dromtrion
**Granskad grupp:** Drömtrion

Jag byggde och körde projektet på en annan dator mot en tom MongoDB i Docker, och gick igenom alla sex stories. Allt jag hittade står i `peer_review_log.md` (P6–P11 och testerna T11–T21).

## Checklistan

| Punkt | Resultat |
|---|---|
| Körbarhet | Bygger och startar. Databasen skapas och seedas av sig själv mot en tom server. README stämmer, utom mallresterna i P10. |
| Varningar | 0 varningar i `dotnet build Projekt.slnx`. |
| Clean code | Tydliga engelska namn och korta metoder. De flesta tal har namn (`MaxChefs`, `MaxDecimals`, `AllowedUnits`), men `80`, `100` och `0.8m` i `CategoryLimitChecker` (rad 60–90) är magiska tal som står på flera ställen. |
| Struktur | Menyer, services och repositories är åtskilda, och menyerna känner bara till interface. Factory, Builder och Repository går att peka ut i er egen kod. |
| Databas | Kopplingen fungerar. Felhantering vid felskriven sträng och när servern inte svarar. "Fält och data" har en motivering för varje fält. |
| Förståelse | Ja. BESLUT.md och kommentarerna gör det lätt att följa varför koden ser ut som den gör. |
| Git | Många små commits från alla tre, med kod från alla. |
| Kommentarer | På svenska, och de flesta förklarar varför. Undantag: P11. |

## Styrkor (tre, med exempel från koden)

1. **En gemensam anslutning med säker numrering.** `MongoContext.GetNextId` (`Data/MongoContext.cs` rad 58–70) räknar upp id:t i ett enda steg i databasen, och `EnsureConnection` (rad 74–86) pingar servern med 5 sekunders timeout. Det ger ett begripligt meddelande i stället för att programmet hänger sig i 30 sekunder. Refactoring 1 i README förklarar bra varför det blev bättre.
2. **Builder som kontrollerar reglerna på ett ställe.** `RecipeBuilder` (`Services/RecipeBuilder.cs`) används både av menyn och av `DatabaseSeeder`, så exempelrecepten får samma kontroll som det användaren skriver in. Att ingredienser kontrolleras i `WithIngredient` och resten i `Build()` är ett genomtänkt val, och det står i beslut 15 tillsammans med alternativen.
3. **Små detaljer som visar att ni tänkt längre.** `Regex.Escape` i sökningen (`Data/MongoRecipeRepository.cs` rad 47) gör att `.*` söks som vanlig text. `WeekCalculator` säger "År 2025 har ingen vecka 53" i stället för att krascha. Varningarna sparas i databasen, så de spammar inte ens efter omstart (T15). Er egen testlogg är dessutom tydlig, med steg, orsak och vem som verifierade.

## Förbättringsförslag (tre, med konkret förslag)

1. **Programmet kan bli omöjligt att starta (P6).** Seeden körs när det inte finns några recept, inte bara när databasen är helt tom, och `GetCategoryId` använder `First(...)`. Tar användaren bort alla recept och kategorin Middag kraschar programmet vid varje start. Fundera på två saker: *När ska exempeldata egentligen läggas in?* och *Vad ska hända om en kategori som seeden räknar med inte finns?* Titta också på att anropet i `Program.cs` rad 31 ligger utanför `try`.
2. **Ta bort resterna från startmallen (P10).** Projektets `README.md` säger att programmet går att köra utan databas och har kvar kolumnen "Vad ni gör". `Services/README.md` beskriver `InMemoryRecipeRepository`, och de fyra `exempel_*.md` ligger kvar. Det är en punkt i `GATES.md`, och den som läser ert repo blir lätt förvirrad.
3. **Gör felmeddelandena giltiga för alla MongoDB-servrar (P8, P11).** Meddelandena i `MongoContext` nämner bara `mongodb+srv://` och Atlas, men läraren kör en lokal server i Docker. Rätta samtidigt kommentaren om miljövariabler i `ConnectionStringProvider.cs` och ta bort paketet som inte används.

Mindre saker, som ni själva väljer om ni rättar eller accepterar med en motivering i loggen: varningen för fel kategori (P7) och mellanslaget i kategorilistan (P9).

Bra jobbat. Det här är ett program som går att använda hemma, och det märks att ni testat det ordentligt.

## Beslut

- [ ] Godkänd
- [x] Ändring begärd (punktlista ovan: 1 och 2 krävs, 3 rekommenderas)
