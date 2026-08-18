namespace Settler.Crafting;

/// <summary>
/// A known crafting recipe: the items it consumes and what it produces.
/// </summary>
internal sealed record Recipe
{
    /// <summary>
    /// Gets the recipe's stable identifier, used to key which recipes the player knows.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the human-readable recipe name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the number of each item required to craft this recipe.
    /// </summary>
    public required IReadOnlyDictionary<ItemType, int> Ingredients { get; init; }

    /// <summary>
    /// Gets the kind of result this recipe produces.
    /// </summary>
    public required RecipeOutputKind OutputKind { get; init; }

    /// <summary>
    /// Gets the item type granted when <see cref="OutputKind"/> is <see cref="RecipeOutputKind.Item"/>.
    /// </summary>
    public ItemType? OutputItemType { get; init; }

    /// <summary>
    /// Gets the number of <see cref="OutputItemType"/> granted per craft.
    /// </summary>
    public int OutputItemCount { get; init; } = 1;

    /// <summary>
    /// Gets the placeable object type produced when <see cref="OutputKind"/> is
    /// <see cref="RecipeOutputKind.Object"/>.
    /// </summary>
    public string? OutputObjectType { get; init; }

    /// <summary>
    /// Gets the <c>res://</c> path to the icon representing this recipe's output.
    /// </summary>
    public required string OutputIconPath { get; init; }
}
