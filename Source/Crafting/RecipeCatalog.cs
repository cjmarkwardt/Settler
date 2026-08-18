namespace Settler.Crafting;

/// <summary>
/// The fixed set of recipes that can exist in the game.
/// </summary>
internal static class RecipeCatalog
{
    /// <summary>
    /// Gets every recipe in the game, in display order.
    /// </summary>
    internal static IReadOnlyList<Recipe> All { get; } =
    [
        new Recipe
        {
            Id = "totem_pole",
            Name = "Totem Pole",
            Ingredients = new Dictionary<ItemType, int> { [ItemType.Leaf] = 5, [ItemType.Rock] = 5 },
            OutputKind = RecipeOutputKind.Object,
            OutputObjectType = PlaceableObjectFactory.TotemPoleType,
            OutputIconPath = "res://Assets/icons/totem-pole.png",
        },
    ];
}
