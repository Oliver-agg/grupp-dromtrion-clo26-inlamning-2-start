# Granskningsnotis (F4)

**Grupp: Drömtrion** 

**Datum: 30 nov 2026**

---

## Vilket område?

`Services/MealPlanService.cs` och `Services/CategoryLimitChecker.cs`. `MealPlanService` tar emot den konkreta klassen `CategoryLimitChecker` i sin konstruktor:

```csharp
public MealPlanService(IMealPlanRepository mealPlans, IRecipeRepository recipes, CategoryLimitChecker limitChecker)
```

## Vad är svagt?

Koppling. Alla andra beroenden i `MealPlanService` är interface (`IMealPlanRepository`, `IRecipeRepository`), men varningskontrollen är en konkret klass. `MealPlanService` är därför hårt kopplad till just den implementationen. Det går inte att byta ut kontrollen, och det går inte att testa `PlanMeal` utan att också köra den riktiga varningslogiken mot databasen. Det bryter mot idén att moduler ska bero på abstraktioner och inte på konkreta klasser, och projektet är i övrigt uppbyggt på det sättet.

## Vad skulle behöva ändras?

1. Skapa `ICategoryLimitChecker` med metoden `List<string> CheckWarnings(DateOnly date)`.
2. Låt `CategoryLimitChecker` implementera interfacet.
3. Ändra konstruktorn i `MealPlanService` så att den tar emot `ICategoryLimitChecker`.
4. Ändra returtypen i `RepositoryFactory.CreateCategoryLimitChecker()` till `ICategoryLimitChecker`.

## Varför har ni inte ändrat det än?

Det fungerar och är testat som det är, och kraven i beställningen kräver inget interface här. Ändringen berör `MealPlanService.cs`, som Oliver äger enligt `BESLUT.md`, och den kräver en ändring i flera filer samtidigt. Det är en risk att göra så nära presentationen, eftersom en felplacerad ändring kan göra att projektet inte bygger för resten av gruppen. Vi har därför valt att dokumentera svagheten i stället. Nästa steg, med mer tid, är att göra ändringen i fyra små steg enligt ordningen ovan, med bygge efter varje steg, och att skriva ett test som använder en låtsasvariant av `ICategoryLimitChecker`.

## Vad har vi ändrat?

Vi skapade interfacet ICategoryLimitChecker med metoden CheckWarnings(DateOnly date).
Vi lät CategoryLimitChecker implementera interfacet och ändrade MealPlanService så att den tar emot ICategoryLimitChecker i sin konstruktor i stället för den konkreta klassen CategoryLimitChecker.
Vi ändrade även returtypen i RepositoryFactory.CreateCategoryLimitChecker() till ICategoryLimitChecker.

## Varför har vi ändrat det? 

Tidigare var MealPlanService direkt beroende av den konkreta klassen CategoryLimitChecker. Det gjorde kopplingen mellan klasserna onödigt stark.

Genom att använda ett interface beror MealPlanService nu på en abstraktion i stället för en specifik implementation. Det gör koden mer flexibel och enklare att testa, eftersom en annan implementation av interfacet kan användas vid behov.

Ändringen följer principen att klasser ska bero på abstraktioner i stället för konkreta implementationer.