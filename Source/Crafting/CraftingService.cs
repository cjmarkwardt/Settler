namespace Settler.Crafting;

/// <summary>
/// Tracks which recipes the player knows and handles ingredient consumption.
/// </summary>
internal interface ICraftingService
{
    /// <summary>
    /// Gets the recipes the player currently knows.
    /// </summary>
    IReadOnlyList<Recipe> KnownRecipes { get; }

    /// <summary>
    /// Gets a value indicating whether the inventory has enough of every ingredient for
    /// <paramref name="recipe"/>.
    /// </summary>
    /// <param name="recipe">The recipe to check.</param>
    /// <returns><see langword="true" /> if it can be crafted right now.</returns>
    bool CanCraft(Recipe recipe);

    /// <summary>
    /// Removes <paramref name="recipe"/>'s ingredients from the inventory.
    /// </summary>
    /// <param name="recipe">The recipe whose ingredients to consume.</param>
    void ConsumeIngredients(Recipe recipe);

    /// <summary>
    /// Grants the default set of known recipes for a brand-new campaign.
    /// </summary>
    void InitializeFreshCampaign();

    /// <summary>
    /// Restores previously saved known recipes.
    /// </summary>
    /// <param name="savedRecipeIds">The IDs of recipes the player knows.</param>
    void RestoreKnownRecipes(IReadOnlyList<string> savedRecipeIds);

    /// <summary>
    /// Gets a snapshot of every known recipe ID, suitable for saving.
    /// </summary>
    /// <returns>The known recipe IDs.</returns>
    IReadOnlyList<string> GetKnownRecipeIdsSnapshot();
}

/// <inheritdoc cref="ICraftingService" />
internal sealed class CraftingService(IInventoryService inventoryService) : ICraftingService
{
    private readonly HashSet<string> knownRecipeIds = [];

    /// <inheritdoc />
    public IReadOnlyList<Recipe> KnownRecipes =>
        RecipeCatalog.All.Where(recipe => knownRecipeIds.Contains(recipe.Id)).ToList();

    /// <inheritdoc />
    public bool CanCraft(Recipe recipe) =>
        recipe.Ingredients.All(ingredient => inventoryService.Counts.GetValueOrDefault(ingredient.Key) >= ingredient.Value);

    /// <inheritdoc />
    public void ConsumeIngredients(Recipe recipe)
    {
        foreach (KeyValuePair<ItemType, int> ingredient in recipe.Ingredients)
        {
            inventoryService.RemoveItems(ingredient.Key, ingredient.Value);
        }
    }

    /// <inheritdoc />
    public void InitializeFreshCampaign()
    {
        knownRecipeIds.Clear();
        knownRecipeIds.Add("totem_pole");
    }

    /// <inheritdoc />
    public void RestoreKnownRecipes(IReadOnlyList<string> savedRecipeIds)
    {
        knownRecipeIds.Clear();

        foreach (string recipeId in savedRecipeIds)
        {
            knownRecipeIds.Add(recipeId);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> GetKnownRecipeIdsSnapshot() => knownRecipeIds.ToList();
}
