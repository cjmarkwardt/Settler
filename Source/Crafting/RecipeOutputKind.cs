namespace Settler.Crafting;

/// <summary>
/// The kind of result a <see cref="Recipe"/> produces.
/// </summary>
internal enum RecipeOutputKind
{
    /// <summary>
    /// The recipe adds items directly to the inventory.
    /// </summary>
    Item,

    /// <summary>
    /// The recipe produces an object that must be placed in the world before its ingredients are
    /// consumed.
    /// </summary>
    Object,
}
