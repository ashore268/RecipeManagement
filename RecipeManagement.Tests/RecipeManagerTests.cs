using System.Collections.Generic;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// Example tests from the assignment specification. Add your own tests as you work.
/// </summary>
public sealed class RecipeManagerTests
{
    [Fact]
    public void Constructor_BuildsRecipeDictionary()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
    }

    [Fact]
    public void InstructionsAreCompletedInFileOrder()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(10));
        Assert.Equal("First step", manager.PeekNextInstruction());
        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.PeekNextInstruction());
    }

    [Fact]
    public void RemovedRecipesAreRestoredLastInFirstOut()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);
        manager.AddRecipeToCookingPlan(20);
        manager.RemoveRecipeFromCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(20);
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
    }
    [Fact]
    public void ShoppingList_CollectsAndClears()
    {
        var manager = CreateManager();
        Assert.Equal(1, manager.AddIngredientsToShoppingList(10));
        Assert.Equal(1, manager.ShoppingItemCount);
        Assert.Contains("1 apple", manager.GetShoppingList());
        manager.ClearShoppingList();
        Assert.Equal(0, manager.ShoppingItemCount);
    }

    [Fact]
    public void AddRecipe_DuplicateIdReturnsFalse()
    {
        var manager = CreateManager();
        var result = manager.AddRecipe(new Recipe { Id = 10, Title = "Dup" });
        Assert.False(result);
    }

    [Fact]
    public void SavedRecipe_AddAndRemove()
    {
        var manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.False(manager.AddSavedRecipe(10));
        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.IsRecipeSaved(10));
    }

    [Fact]
    public void SearchByTitle_FindsMatchingRecipes()
    {
        var manager = CreateManager();
        var results = manager.SearchByTitle("Recipe A");
        Assert.Single(results);
        Assert.Equal("Recipe A", results[0].Title);
    }

    [Fact]
    public void SearchByIngredient_FindsMatchingRecipes()
    {
        var manager = CreateManager();

        var lower = manager.SearchByIngredient("apple");
        Assert.Single(lower);
        Assert.Equal(10, lower[0].Id);

        var upper = manager.SearchByIngredient("APPLE");
        Assert.Single(upper);
        Assert.Equal(10, upper[0].Id);

        var none = manager.SearchByIngredient("chicken");
        Assert.Empty(none);
    }

    [Fact]
    public void HighestProteinReport_OrdersAndExcludesMissingData()
    {
        var manager = new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 1,
                Title = "Low",
                Nutrition = new NutritionInfo { ProteinG = 10 }
            },
            new Recipe
            {
                Id = 2,
                Title = "High",
                Nutrition = new NutritionInfo { ProteinG = 50 }
            },
            new Recipe
            {
                Id = 3,
                Title = "Mid",
                Nutrition = new NutritionInfo { ProteinG = 30 }
            },
            new Recipe
            {
                Id = 4,
                Title = "No nutrition"
            },
            new Recipe
            {
                Id = 5,
                Title = "Null protein",
                Nutrition = new NutritionInfo { ProteinG = null }
            }
        });

        // Top two are the 50 g and 30 g recipes, in descending order.
        var topTwo = manager.GetHighestProteinRecipes(2);
        Assert.Equal(2, topTwo.Count);
        Assert.Equal(2, topTwo[0].Id);
        Assert.Equal(3, topTwo[1].Id);

        // Recipes with no nutrition or a null protein are excluded.
        var all = manager.GetHighestProteinRecipes(10);
        Assert.Equal(3, all.Count);
        Assert.DoesNotContain(all, r => r.Id == 4 || r.Id == 5);

        // A non-positive count returns an empty result.
        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-3));
    }

    [Fact]
    public void IntegratedWorkflow_SearchesAndManagesSavedRecipes()
    {
        var manager = CreateManager();

        // Part A still works: catalogue holds two recipes.
        Assert.Equal(2, manager.RecipeCount);

        // Part B search by title and by ingredient over the loaded catalogue.
        var byTitle = manager.SearchByTitle("Recipe A");
        Assert.Single(byTitle);

        var byIngredient = manager.SearchByIngredient("apple");
        Assert.Equal(10, byIngredient[0].Id);

        // Part B saved-recipe feature: add, check, then remove.
        Assert.True(manager.AddSavedRecipe(10));
        Assert.True(manager.IsRecipeSaved(10));
        Assert.Contains(10, manager.GetSavedRecipes());
        Assert.True(manager.RemoveSavedRecipe(10));
        Assert.False(manager.IsRecipeSaved(10));
    }

    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Recipe A",
                Ingredients = new() { "1 apple" },
                Instructions = new() { "First step", "Second step" }
            },
            new Recipe
            {
                Id = 20,
                Title = "Recipe B"
            }
        });
    }
}
