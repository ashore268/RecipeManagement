# Recipe Management System

A C# recipe management system built for Software Development Practice (Parts A and B). The solution keeps the console application, core library and tests in three separate projects.

## Project structure

- `RecipeManagement.Core/` — recipe models, JSON loader, public API and the `RecipeManager` implementation.
- `RecipeManagement.Application/` — the supplied console menu.
- `RecipeManagement.Tests/` — xUnit tests for Parts A and B.
- `data/recipes.json` — the recipe dataset.
- `Design.md` — Part B collection choice, integration notes and complexity.

## Implemented features

**Part A** uses five collections:

- `Dictionary<int, Recipe>` for recipe storage and ID lookup.
- `List<string>` for the shopping list.
- `LinkedList<int>` for the cooking plan.
- `Stack<int>` for recently removed plan recipes.
- `Queue<string>` for cooking instructions.

**Part B** adds:

- Case-insensitive LINQ title and ingredient searches.
- A highest-protein report using LINQ.
- A saved/favourite recipe feature using `HashSet<int>`.

## Build, test and run

From the repository root (where `RecipeManagement.sln` lives):

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

The solution targets .NET 10. All 10 tests should pass.
