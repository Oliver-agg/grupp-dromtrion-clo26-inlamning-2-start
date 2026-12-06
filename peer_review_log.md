# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | Drömtrion |
| Granskare (grupp, personer) | Marcus Medina (MM). Ingen annan grupp granskade, så läraren granskar i rollen som studerande. |
| Datum för granskningen | 2026-12-05 |
| Granskaren har bjudits in som medarbetare (ja/nej) | ja |
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | |

**Regel:** en annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

---

## Ärenden

Ett ärende per problem. Ett nytt ärende för varje nytt problem. Numrera i ordning: `P1`, `P2`, `P3` och så vidare.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------|
| P1 | 2026-11-27 | bugg | Filippa | `RecipeBuilder` byggde inte: `private interface _categoryId` i stället för `private int`, och två rader i `ByChef` låg i fel block ("unreachable code"). | Bygget går igenom utan fel | löst | Rättade typen till `int` och flyttade klammern i `ByChef`. Hände före commit. |
| P2 | 2026-11-27 | quirk | Filippa | Kockarna i Atlas hade fält som inte längre finns i `Chef` (efternamn, religion med mera). De kunde ge fel vid läsning, och personuppgifter låg kvar i databasen. | Collectionen `chefs` stämmer med nya `Chef` (bara Id och FirstName) | löst | Tömde collectionen `chefs` i Atlas. Kocken Kim lades in på nytt vid start, bara med förnamn. |
| P3 | 2026-11-27 | krångel | Filippa | Med giltig sträng gav inloggningen "Unable to authenticate using sasl protocol mechanism SCRAM-SHA-1". Atlas godkände inte inloggningen. Orsaken är inte fastställd. | Inloggningen fungerar | löst | Skapade en ny databasanvändare i Atlas med ett enkelt lösenord (bara bokstäver och siffror) och satte om `DB_CONNECTION`. |
| P4 | 2026-11-27 | krångel | Filippa | Programmet startade inte: "The connection string is not valid". Lösenordet saknades i strängen i user-secrets. | Programmet ansluter till databasen | löst | Satte om `DB_CONNECTION` med en komplett sträng (enkla citattecken i PowerShell). |
| P5 | 2026-11-28 | bugg | Filippa | En felskriven connectionstring (P4) fick programmet att krascha i `MongoContext` i stället för att visa ett meddelande. | Ett meddelande på svenska, ingen krasch | löst | Oliver lade in en `try/catch` för `MongoConfigurationException` i `MongoContext` (commit 54916c5). |
| P6 | 2026-12-05 | bugg | Granskare (MM) | Ta bort alla recept (val 4) och kategorin Middag (val 9 → 3). Avsluta och starta om. | Programmet startar, och seeden hoppar över eller anpassar sig | löst | |
| P7 | 2026-12-05 | quirk | Granskare (MM) | Planera 4 recept i Bakning vecka 51 utan gräns. Sätt gränsen 5 för Bakning. Planera sedan Soppa (Lunch) samma vecka. | Varningen gäller den kategori som planeras | accepterad | |
| P8 | 2026-12-05 | quirk | Granskare (MM) | Sätt `DB_CONNECTION` till `trasig`, eller till en lokal server som inte svarar. | Meddelandet passar alla MongoDB-servrar, även lokal Docker | löst | |
| P9 | 2026-12-05 | quirk | Granskare (MM) | Sätt en gräns på en kategori och lista kategorierna (val 9 → 1). | `Bakning (högst 5 per vecka)` | löst | |
| P10 | 2026-12-05 | krångel | Granskare (MM) | Läs `Recept-Konsol/README.md`, `Services/README.md` och mapparna `Models`, `Services`, `Data` och `UI`. | Inga rester från startmallen | löst | |
| P11 | 2026-12-05 | quirk | Granskare (MM) | Läs `ConnectionStringProvider.cs` och `Recept-Konsol.csproj`. | Kommentaren och paketen stämmer med koden | löst | |

**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.

---

## Detaljer per ärende

Kopiera blocket nedan för varje ärende. Fyll i så mycket som ni kan. Ett kort svar är bättre än ingen logg.

### P1: RecipeBuilder byggde inte

- **Typ:** bugg
- **Hittad av:** Filippa
- **Datum:** 2026-11-27
- **Steg för att återskapa:**  Kör `dotnet build Projekt.slnx` med `private interface _categoryId;` i `RecipeBuilder`.
- **Förväntat:** Bygget går igenom.
- **Faktiskt:** Fyra felmeddelanden (CS0118, CS0119, CS0161 och en varning, CS0162).
- **Fel-meddelande (om något):** `'RecipeBuilder._categoryId' is a type but is used like a variable`, och `not all code paths return a value`.
- **Orsak (om ni vet den):** Två skrivfel när koden skrevs in: `interface` i stället för `int`, och en slutklammer på fel ställe i `ByChef`.
- **Åtgärd:** Rättade typen och flyttade klammern. Fixat före commit, så det finns ingen commit-hash.
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur. Filippa, `dotnet build` utan fel.
- **Status:** öppen / löst / accepterat (och varför, om accepterat). löst

### P2: Gamla kockar i Atlas med fält som inte längre finns

- **Typ:** quirk
- **Hittad av:** Filippa
- **Datum:** 2026-11-27
- **Steg för att återskapa:**  Förenkla `Chef` till Id och FirstName och kör mot en databas som redan har kockar med de gamla fälten.
- **Förväntat:** `chefs` innehåller bara Id och FirstName.
- **Faktiskt:** De gamla dokumenten hade kvar efternamn, religion med mera.
- **Fel-meddelande (om något):** Inget. Åtgärden gjordes innan något fel hann visas.
- **Orsak (om ni vet den):** Databasen seedades med den gamla `Chef`-klassen, och en ändrad klass ändrar inte data som redan ligger i Atlas.
- **Åtgärd:** Tömde collectionen `chefs` i Atlas. Vid nästa start seedades kocken Kim om, bara med förnamn.
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur. Filippa, genom att lista kockar (val 7) och titta på dokumenten i Atlas.
- **Status:** öppen / löst / accepterat (och varför, om accepterat). löst

### P3: Autentitisering mot Atlas misslyckades

- **Typ:** krångel
- **Hittad av:** Filippa
- **Datum:** 2026-11-27
- **Steg för att återskapa:**  Kör programmet med en giltig sträng, med min IP-adress godkänd under Network Access i Atlas.
- **Förväntat:** Inloggning och anslutning.
- **Faktiskt:** Programmet visade "Kunde inte ansluta till databasen".
- **Fel-meddelande (om något):** `Unable to authenticate using sasl protocol mechanism SCRAM-SHA-1.`
- **Orsak (om ni vet den):** Okänd. Användarnamn och lösenord godkändes inte av Atlas.
- **Åtgärd:** Skapade en ny databasanvändare med läs- och skrivrättigheter och ett lösenord med bara bokstäver och siffror, och satte om `DB_CONNECTION`.
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur. Filippa, programmet startade och kockarna kunde listas.
- **Status:** öppen / löst / accepterat (och varför, om accepterat). löst

### P4: Connectionstringen är ogiltig

- **Typ:** krångel
- **Hittad av:** Filippa
- **Datum:** 2026-11-27
- **Steg för att återskapa:** Sätt `DB_CONNECTION` i user-secrets med ett tomt lösenord (`användare:@kluster`) och kör `dotnet run --project Recept-Konsol`.
- **Förväntat:** Programmet ansluter till Atlas.
- **Faktiskt:** Programmet kraschade i `MongoContext`.
- **Fel-meddelande (om något):** `MongoConfigurationException: The connection string is not valid.`
- **Orsak (om ni vet den):** ** Lösenordet saknades i strängen, så MongoDB-drivrutinen kunde inte tolka den.
- **Åtgärd:** Satte om `DB_CONNECTION` med en komplett sträng. Ingen kodändring.
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur. Filippa, genom att starta programmet och se menyn.
- **Status:** öppen / löst / accepterat (och varför, om accepterat). löst

### P5: Felskriven connectionstring kraschade programmet

- **Typ:** bugg
- **Hittad av:** Filippa (upptäcktes i P4)
- **Datum:** 2026-11-28
- **Steg för att återskapa:** Sätt `DB_CONNECTION` till en felskriven sträng, till exempel `trasig`, och kör `dotnet run --project Recept-Konsol`.
- **Förväntat:** Ett meddelande på svenska, och programmet avslutas snyggt.
- **Faktiskt:** Programmet kraschade med ett engelskt felmeddelande.
- **Fel-meddelande (om något):** `MongoConfigurationException: The connection string is not valid.`
- **Orsak (om ni vet den):** `MongoContext` fångade bara fel när databasen pingades. En felskriven sträng ger fel redan när den tolkas, före pingen.
- **Åtgärd:** `try/catch` runt `MongoClientSettings.FromConnectionString` som gör om felet till ett `InvalidOperationException` med svenskt meddelande. `Program.cs` fångar det redan. Commit `54916c5`.
- **Verifierad av:** Oliver, `dotnet build` utan fel.
- **Status:** löst

### P6: Programmet kraschar vid start om Middag eller Lunch saknas

- **Typ:** bugg
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Starta mot en tom MongoDB. Ta bort alla recept (val 4, svara j). Ta bort kategorin Middag (val 9 → 3). Avsluta och starta om.
- **Förväntat:** Programmet startar. Antingen seedas inga recept, eller så hamnar de i en kategori som finns.
- **Faktiskt:** Programmet kraschar innan menyn visas, och det går inte att starta igen förrän någon lägger tillbaka kategorin direkt i databasen.
- **Fel-meddelande (om något):** `System.InvalidOperationException: Sequence contains no matching element` i `DatabaseSeeder.GetCategoryId` (`Data/DatabaseSeeder.cs` rad 47), anropad från `Program.cs` rad 31.
- **Orsak (om ni vet den):** Seeden körs när det inte finns några recept, inte bara när databasen är helt tom. `First(...)` kastar när kategorin saknas, och anropet i `Program.cs` ligger utanför `try`.
- **Åtgärd:** Seeden körs bara vid första start, när det varken finns kockar eller recept. Saknas en kategori läggs receptet i "Övrigt" i stället för att `First` kraschar. Anropet i `Program.cs` ligger nu inne i `try`.
- **Verifierad av:** Oliver, mot en tom testdatabas. Tog bort alla recept och Middag, startade om, och programmet startade.
- **Status:** Löst

### P7: Varning för en annan kategori än den som planeras

- **Typ:** quirk
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Planera receptet Bulle (Bakning) fyra gånger vecka 51 (14–17 dec 2026) utan gräns. Sätt gränsen 5 för Bakning. Planera Soppa (Lunch) 18 dec.
- **Förväntat:** Ingen varning, eftersom Lunch inte har någon gräns.
- **Faktiskt:** `! Bakning är på 80 % av gränsen.` visas när en lunch planeras.
- **Orsak (om ni vet den):** `CheckWarnings` (`Services/CategoryLimitChecker.cs` rad 49) går igenom alla kategorier med gräns, inte bara den planerade måltidens kategori. Ni kan välja att behålla det, men skriv i så fall varför (status "accepterat").
- **Åtgärd:** Vi behåller beteendet. Alla kategorier med gräns kontrolleras, så att ingen varning missas när en gräns sätts i efterhand. Varningen visas bara en gång per kategori och vecka.
- **Verifierad av:** Oliver
- **Status:** accepterat

### P8: Felmeddelandena handlar bara om Atlas

- **Typ:** quirk
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Sätt `DB_CONNECTION` till `trasig` och starta. Sätt den sedan till `mongodb://localhost:1` och starta.
- **Förväntat:** Meddelanden som hjälper även den som kör MongoDB lokalt i Docker (som läraren gör).
- **Faktiskt:** "Kontrollera att den börjar med mongodb+srv://" och "att din IP-adress finns i Atlas". En lokal sträng börjar med `mongodb://`, och det finns ingen Atlas.
- **Orsak (om ni vet den):** Texterna i `Data/MongoContext.cs` rad 38–39 och 83–84 skrevs när ni bara körde mot Atlas.
- **Åtgärd:** Felmeddelandena i `MongoContext` gäller nu alla MongoDB-servrar: `mongodb://` eller `mongodb+srv://`, och servern ska vara igång. Atlas nämns bara som extra tips.
- **Verifierad av:** Oliver
- **Status:** löst

### P9: Mellanslag saknas i kategorilistan

- **Typ:** quirk
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Sätt gränsen 5 för Bakning och lista kategorierna.
- **Förväntat:** `5. Bakning (högst 5 per vecka)`
- **Faktiskt:** `5. Bakning(högst 5 per vecka)`
- **Orsak (om ni vet den):** `UI/CategoryMenu.cs` rad 32–33.
- **Åtgärd:** Lade till mellanslaget i `CategoryMenu`, så att det står "Efterrätt (högst 5 per vecka)".
- **Verifierad av:** Oliver
- **Status:** löst

### P10: Rester från startmallen

- **Typ:** krångel
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Läs projektmappens filer.
- **Förväntat:** Inga rester från mallen (punkt i `GATES.md`).
- **Faktiskt:**
  - `Recept-Konsol/README.md` säger "Programmet går att köra direkt, utan databas" och har kolumnen "Vad ni gör" med instruktioner till er. Ert program kräver en databas.
  - `Services/README.md` nämner `InMemoryRecipeRepository` och `NotImplementedException`, som inte finns längre.
  - `exempel_book.md`, `exempel_book_repository.md`, `exempel_mongo_context.md` och `exempel_konsol_meny.md` ligger kvar i `Models/`, `Services/`, `Data/` och `UI/`.
- **Åtgärd:** Tog bort de fyra `exempel_*.md` och mallens README i `Data/`, `Models/`, `Services/` och `UI/`. Skrev om `Recept-Konsol/README.md` så att den beskriver vårt program.
- **Verifierad av:** Oliver
- **Status:** löst

### P11: Kommentar och paket om miljövariabler

- **Typ:** quirk
- **Hittad av:** Granskare (MM)
- **Datum:** 2026-12-05
- **Steg för att återskapa:** Läs `Data/ConnectionStringProvider.cs` och `Recept-Konsol.csproj`.
- **Förväntat:** Kommentaren beskriver vad koden gör, och projektet har bara de paket som används.
- **Faktiskt:** Kommentaren på rad 6 säger "och sedan bland miljövariabler", men koden läser bara user-secrets (ni tog bort miljövariablerna i commit `94d5e67`). Paketet `Microsoft.Extensions.Configuration.EnvironmentVariables` ligger kvar i `.csproj`.
- **Åtgärd:** Rättade kommentaren i `ConnectionStringProvider` och tog bort paketet `EnvironmentVariables`, som inte längre används.
- **Verifierad av:** Oliver
- **Status:** löst
---

## Tester

Testerna körs mot Atlas med `dotnet run --project Recept-Konsol`.

| ID | Datum | Vem | Vad testades | Förväntat | Resultat |
|----|-------|-----|--------------|-----------|----------|
| T1 | 2026-11-28 | Oliver | Story 2: måltid söndag 15 november 2026, visa vecka 46 | Måltiden visas i vecka 46 | OK |
| T2 | 2026-11-28 | Oliver | Story 5: ta bort recept, svara "n" | "Inget togs bort", receptet finns kvar | OK |
| T3 | 2026-11-28 | Oliver | Inköpslista vecka 47: Pannkakor två gånger, Tomatsoppa en gång | Samma ingrediens med samma enhet summeras, t.ex. 5 dl vetemjöl | OK |
| T4 | 2026-11-28 | Oliver | Visa veckoplan för 2025 vecka 53 | "År 2025 har ingen vecka 53." | OK |
| T5 | 2026-11-28 | Oliver | Planera recept 99 | Varning direkt, ingen fråga om datum | OK |
| T6 | 2026-11-28 | Oliver | Starta om och visa vecka 47 | Måltiderna finns kvar (sparas i Atlas) | OK |
| T7 | 2026-11-28 | Filippa | Story 1: La till receptet "Pannkakor test" (kategori Efterrätt), kock Kim, 4 portioner, 2,5 dl vetemjöl och 6 dl mjölk). Kontrollerade i Atlas, startade om och visade receptet med val 3, och visade det för 2 portioner med val 8.| Receptet sparas i Atlas och finns kvar efter omstart. Visar "2,5 dl vetemjöl" för 4 portioner, "Kategori: Efterrätt" och "Kock: Kim", och "1,25 dl vetemjöl" för 2 portioner. Receptet är sedan testet borttaget. | OK |
| T8 | 2026-11-28 | Filippa | Story 6: La till en ingrediens med mängden "abc", sedan mängden 0. Avslutade utan fler ingredienser och visade receptet. | "Skriv ett tal, till exempel 2,5" vid "abc" och "Mängden måste vara större än 0" vid 0. Ingen ingrediens sparas, och programmet kraschar inte. | OK |
| T9 | 2026-12-04 | Daniella | Story 3: En veckogräns på 5 sattes för kategorin Efterrätt. Därefter planerades 3, 4 och 5 efterrätter under samma vecka | En varning visas vid 80 % och en vid 100 %. 80 %-varningen visas inte igen under samma vecka. | OK |
| T10 | 2026-12-04 | Daniella | Story 4: Kategorin Grill skapades och två recept kopplades till den. Därefter togs kategorin bort. | Båda recepten finns kvar och har flyttats till kategorin Övrigt. | OK |
| T11 | 2026-12-05 | Granskare (MM) | `dotnet build Projekt.slnx` på en annan dator | 0 fel, 0 varningar | OK |
| T12 | 2026-12-05 | Granskare (MM) | Första start mot en tom MongoDB i Docker (`mongodb://localhost:…`) | Sex kategorier, kocken Kim och två recept seedas | OK |
| T13 | 2026-12-05 | Granskare (MM) | Story 1: Pannkakor i Efterrätt, 4 portioner, visa för 2 portioner | "2,5 dl vetemjöl" och "1,25 dl vetemjöl" | OK |
| T14 | 2026-12-05 | Granskare (MM) | Story 2: Pannkakor söndag 15 nov 2026, visa vecka 46 och 47 | Finns i vecka 46, inte i 47 | OK |
| T15 | 2026-12-05 | Granskare (MM) | Story 3: Efterrätt med gränsen 5, planera 4, 5 och 6 gånger. Starta om och planera en till | 80 % vid 4, 100 % vid 5, ingen ny varning efter det, inte heller efter omstart | OK |
| T16 | 2026-12-05 | Granskare (MM) | Story 4: kategorin Grill med två recept, ta bort Grill. Försök ta bort Övrigt, lägga till tomt namn och "efterrätt" | Recepten i Övrigt. Övrigt kan inte tas bort. Meddelanden vid tomt namn och dubblett | OK |
| T17 | 2026-12-05 | Granskare (MM) | Story 5: ta bort recept, svara "n", sedan "x" och "j" | "Inget togs bort", "Svara j eller n", sedan borttaget | OK |
| T18 | 2026-12-05 | Granskare (MM) | Story 6: mängd "abc", 0 och enheten "kopp" | Tre meddelanden, ingen krasch, bara giltiga ingredienser sparas | OK |
| T19 | 2026-12-05 | Granskare (MM) | Okänt datum 2026-02-30, vecka 53 år 2025, sjätte kocken, sök på `.*` | Meddelanden, ingen krasch. `.*` söks som vanlig text | OK |
| T20 | 2026-12-05 | Granskare (MM) | Inköpslista vecka 47 med Pannkakor sex gånger | Mjölk och vetemjöl summerade på en rad var (36 dl, 15 dl) | OK |
| T21 | 2026-12-05 | Granskare (MM) | Seeden efter att alla recept och kategorin Middag tagits bort | Programmet startar | Fel, se P6 |

## Sammanfattning

- Antal ärenden totalt: 11 (P1–P5 från vår egen testning, P6–P11 från granskningen 2026-12-05)
- Antal lösta: 10
- Antal accepterade (kvar, med motivering): 1
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång: Det tog väldigt lång tid att göra ai-prompten. Det var väldigt mycket småfel här o där och det blev väldigt krångligt att behöva hoppa fram och tillbaka mellan allting för att rätta felen. Hade det blivit en nästa gång så hade vi nog kört igång med prompten tidigare i projektet och fixat koden och markdown filerna omgående. 
