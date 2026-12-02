using System;
using System.Collections.Generic;
using MealOptimizerApi;
using Xunit;

namespace MealOptimizerApi.Tests;

public class RecipeOptimizerTests
{
    [Fact]
    public void Optimize_AssessmentIngredients_FedsMaximum12PeopleAndAccountsForStock()
    {
        var ingredients = new Dictionary<string, int>
        {
            ["Cucumber"] = 2,
            ["Olives"] = 2,
            ["Lettuce"] = 3,
            ["Meat"] = 6,
            ["Tomato"] = 6,
            ["Cheese"] = 8,
            ["Dough"] = 10
        };

        var result = new RecipeOptimizer().Optimize(ingredients);

        Assert.Equal(12, result.PeopleFed);

        foreach (var ingredient in ingredients)
        {
            Assert.InRange(
                result.IngredientsUsed[ingredient.Key],
                0,
                ingredient.Value);

            Assert.Equal(
                ingredient.Value,
                result.IngredientsUsed[ingredient.Key]
                    + result.Leftovers[ingredient.Key]);
        }
    }

    [Fact]
    public void Optimize_ZeroIngredients_FedsNoPeople()
    {
        var ingredients = new Dictionary<string, int>
        {
            ["Cucumber"] = 0,
            ["Olives"] = 0,
            ["Lettuce"] = 0,
            ["Meat"] = 0,
            ["Tomato"] = 0,
            ["Cheese"] = 0,
            ["Dough"] = 0
        };

        var result = new RecipeOptimizer().Optimize(ingredients);

        Assert.Equal(0, result.PeopleFed);
        Assert.Empty(result.Recipes);
    }

    [Fact]
    public void Optimize_InsufficientIngredients_CannotMakeARecipe()
    {
        var ingredients = new Dictionary<string, int>
        {
            ["Dough"] = 1
        };

        var result = new RecipeOptimizer().Optimize(ingredients);

        Assert.Equal(0, result.PeopleFed);
        Assert.Empty(result.Recipes);
        Assert.Equal(0, result.IngredientsUsed["Dough"]);
        Assert.Equal(1, result.Leftovers["Dough"]);
    }

    [Fact]
    public void Optimize_SandwichIngredients_MakesOneSandwich()
    {
        var ingredients = new Dictionary<string, int>
        {
            ["Cucumber"] = 1,
            ["Dough"] = 1
        };

        var result = new RecipeOptimizer().Optimize(ingredients);

        Assert.Equal(1, result.PeopleFed);
        Assert.Equal(1, result.Recipes["Sandwich"]);
        Assert.Equal(1, result.IngredientsUsed["Cucumber"]);
        Assert.Equal(1, result.IngredientsUsed["Dough"]);
        Assert.Equal(0, result.Leftovers["Cucumber"]);
        Assert.Equal(0, result.Leftovers["Dough"]);
    }

    [Fact]
    public void Optimize_NegativeIngredientQuantity_ThrowsArgumentOutOfRangeException()
    {
        var ingredients = new Dictionary<string, int>
        {
            ["Dough"] = -1
        };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RecipeOptimizer().Optimize(ingredients));
    }
}
