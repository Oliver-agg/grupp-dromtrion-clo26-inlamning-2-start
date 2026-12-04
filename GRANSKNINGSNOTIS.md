# Granskningsnotis (F4)

**Grupp: Drömtrion** 

**Datum: 30 nov 2026**

---

## Vilket område?

`Services/MealPlanService.cs` och `Services/CategoryLimitChecker.cs`. `MealPlanService` tog tidigare emot den konkreta klassen `CategoryLimitChecker` i sin konstruktor.

## Vad är svagt?

Koppling. Alla andra beroenden i `MealPlanService` är interface (`IMealPlanRepository`, `IRecipeRepository`), men varningskontrollen var en konkret klass. `MealPlanService` var därför hårt kopplad till just den implementationen. Det gjorde det svårare att byta ut kontrollen och att testa `PlanMeal` separat från den riktiga varningslogiken. Det gick emot idén att moduler ska bero på abstraktioner och inte på konkreta klasser.

## Vad skulle behöva ändras?

1. Skapa `ICategoryLimitChecker` med metoden `List<string> CheckWarnings(DateOnly date)`.
2. Låta `CategoryLimitChecker` implementera interfacet.
3. Ändra konstruktorn i `MealPlanService` så att den tar emot `ICategoryLimitChecker`.
4. Ändra returtypen i `RepositoryFactory.CreateCategoryLimitChecker()` till `ICategoryLimitChecker`.

## Varför har ni inte ändrat det än?

När vi först dokumenterade svagheten hade vi valt att inte göra ändringen direkt. Den berörde `MealPlanService.cs`, som Oliver äger enligt `BESLUT.md`, och krävde ändringar i flera filer. Vi ville undvika att riskera att projektet slutade bygga. Därför dokumenterade vi först svagheten och planerade ändringen i mindre steg. Vi har sedan genomfört ändringen.

## Vad har vi ändrat?

Vi skapade interfacet `ICategoryLimitChecker` med metoden `List<string> CheckWarnings(DateOnly date)`.

Vi lät `CategoryLimitChecker` implementera interfacet och ändrade `MealPlanService` så att den tar emot `ICategoryLimitChecker` i sin konstruktor i stället för den konkreta klassen `CategoryLimitChecker`.

Vi ändrade även returtypen i `RepositoryFactory.CreateCategoryLimitChecker()` till `ICategoryLimitChecker`.

## Varför har vi ändrat det?

Tidigare var `MealPlanService` direkt beroende av den konkreta klassen `CategoryLimitChecker`. Det gjorde kopplingen mellan klasserna onödigt stark.

Genom att använda ett interface beror `MealPlanService` nu på en abstraktion i stället för en specifik implementation. Det gör koden mer flexibel och enklare att testa, eftersom en annan implementation av interfacet kan användas vid behov.

Ändringen följer principen att klasser ska bero på abstraktioner i stället för konkreta implementationer.