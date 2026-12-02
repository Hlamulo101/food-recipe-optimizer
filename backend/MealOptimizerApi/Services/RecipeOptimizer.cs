namespace MealOptimizerApi;

public sealed record OptimizeRequest(
    Dictionary<string, int> AvailableIngredients);

public sealed record OptimizationResult(
    int PeopleFed,
    Dictionary<string, int> Recipes,
    Dictionary<string, int> IngredientsUsed,
    Dictionary<string, int> Leftovers);

public sealed class RecipeOptimizer
{
    private sealed record Recipe(
        string Name,
        int PeopleFed,
        Dictionary<string, int> Ingredients);

    private static Recipe Define(
        string name,
        int peopleFed,
        params (string Ingredient, int Amount)[] ingredients)
    {
        var amounts = ingredients.ToDictionary(
            item => item.Ingredient,
            item => item.Amount,
            StringComparer.OrdinalIgnoreCase);

        return new Recipe(name, peopleFed, amounts);
    }

    private static readonly Recipe[] RecipeList =
    [
        Define("Burger", 1,
            ("Meat", 1), ("Lettuce", 1), ("Tomato", 1),
            ("Cheese", 1), ("Dough", 1)),

        Define("Pie", 1,
            ("Dough", 2), ("Meat", 2)),

        Define("Sandwich", 1,
            ("Dough", 1), ("Cucumber", 1)),

        Define("Pasta", 2,
            ("Dough", 2), ("Tomato", 1),
            ("Cheese", 2), ("Meat", 1)),

        Define("Salad", 3,
            ("Lettuce", 2), ("Tomato", 2),
            ("Cucumber", 1), ("Cheese", 2), ("Olives", 1)),

        Define("Pizza", 4,
            ("Dough", 3), ("Tomato", 2),
            ("Cheese", 3), ("Olives", 1))
    ];

    public OptimizationResult Optimize(
        Dictionary<string, int> availableIngredients)
    {
        ArgumentNullException.ThrowIfNull(availableIngredients);

        if (availableIngredients.Any(ingredient => ingredient.Value < 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(availableIngredients),
                "Ingredient quantities cannot be negative.");
        }
        var available = new Dictionary<string, int>(
            availableIngredients,
            StringComparer.OrdinalIgnoreCase);

        var remaining = new Dictionary<string, int>(
            available,
            StringComparer.OrdinalIgnoreCase);

        var bestRemaining = new Dictionary<string, int>(
            remaining,
            StringComparer.OrdinalIgnoreCase);

        var currentCounts = new int[RecipeList.Length];
        var bestCounts = new int[RecipeList.Length];
        var bestPeopleFed = 0;

        Search(0, 0);

        var selectedRecipes = new Dictionary<string, int>(
            StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < RecipeList.Length; i++)
        {
            if (bestCounts[i] > 0)
            {
                selectedRecipes[RecipeList[i].Name] = bestCounts[i];
            }
        }

        var used = available.ToDictionary(
            item => item.Key,
            item => item.Value - bestRemaining.GetValueOrDefault(item.Key),
            StringComparer.OrdinalIgnoreCase);

        var leftovers = available.ToDictionary(
            item => item.Key,
            item => bestRemaining.GetValueOrDefault(item.Key),
            StringComparer.OrdinalIgnoreCase);

        return new OptimizationResult(
            bestPeopleFed,
            selectedRecipes,
            used,
            leftovers);

        void Search(int recipeIndex, int peopleFed)
        {
            if (recipeIndex == RecipeList.Length)
            {
                if (peopleFed > bestPeopleFed)
                {
                    bestPeopleFed = peopleFed;
                    Array.Copy(currentCounts, bestCounts, currentCounts.Length);

                    bestRemaining = new Dictionary<string, int>(
                        remaining,
                        StringComparer.OrdinalIgnoreCase);
                }

                return;
            }

            var recipe = RecipeList[recipeIndex];

            var maxQuantity = recipe.Ingredients.Min(item =>
                remaining.GetValueOrDefault(item.Key) / item.Value);

            for (var quantity = 0; quantity <= maxQuantity; quantity++)
            {
                foreach (var item in recipe.Ingredients)
                {
                    remaining[item.Key] = remaining.GetValueOrDefault(item.Key) - quantity * item.Value;
                }

                currentCounts[recipeIndex] = quantity;

                Search(
                    recipeIndex + 1,
                    peopleFed + quantity * recipe.PeopleFed);

                foreach (var item in recipe.Ingredients)
                {
                    remaining[item.Key] = remaining.GetValueOrDefault(item.Key) + quantity * item.Value;
                }
            }

            currentCounts[recipeIndex] = 0;
        }
    }
}

