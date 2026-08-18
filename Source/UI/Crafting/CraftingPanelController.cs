namespace Settler.UI.Crafting;

/// <summary>
/// Shows a scrollable list of known recipes on the left and the selected recipe's ingredient
/// requirements and craft button on the right.
/// </summary>
internal sealed partial class CraftingPanelController : Control
{
    private ICraftingService craftingService = null!;
    private IInventoryService inventoryService = null!;
    private VBoxContainer recipeListContainer = null!;
    private VBoxContainer recipeDetailContainer = null!;
    private ButtonGroup recipeButtonGroup = null!;
    private Recipe? selectedRecipe;

    /// <summary>
    /// Raised when the player crafts a recipe whose output is an object that must be placed.
    /// </summary>
    internal event Action<Recipe>? PlacementRequested;

    /// <inheritdoc />
    public override void _Ready()
    {
        craftingService = ServiceLocator.Provider.GetRequiredService<ICraftingService>();
        inventoryService = ServiceLocator.Provider.GetRequiredService<IInventoryService>();

        recipeListContainer = GetNode<VBoxContainer>("%RecipeListContainer");
        recipeDetailContainer = GetNode<VBoxContainer>("%RecipeDetailContainer");
        recipeButtonGroup = new ButtonGroup();
    }

    /// <summary>
    /// Rebuilds the recipe list and detail panel from the currently known recipes and inventory
    /// contents.
    /// </summary>
    internal void Refresh()
    {
        foreach (Node child in recipeListContainer.GetChildren())
        {
            child.QueueFree();
        }

        IReadOnlyList<Recipe> knownRecipes = craftingService.KnownRecipes;

        if (selectedRecipe is null || !knownRecipes.Contains(selectedRecipe))
        {
            selectedRecipe = knownRecipes.Count > 0 ? knownRecipes[0] : null;
        }

        foreach (Recipe recipe in knownRecipes)
        {
            recipeListContainer.AddChild(BuildRecipeRow(recipe));
        }

        RefreshDetail();
    }

    private Button BuildRecipeRow(Recipe recipe)
    {
        Button row = new()
        {
            Text = recipe.Name,
            ToggleMode = true,
            ButtonPressed = recipe == selectedRecipe,
            ButtonGroup = recipeButtonGroup,
            Alignment = HorizontalAlignment.Left,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        };

        row.Pressed += () =>
        {
            selectedRecipe = recipe;
            RefreshDetail();
        };

        return row;
    }

    private void RefreshDetail()
    {
        foreach (Node child in recipeDetailContainer.GetChildren())
        {
            child.QueueFree();
        }

        if (selectedRecipe is null)
        {
            recipeDetailContainer.AddChild(new Label { Text = "No known recipes yet." });
            return;
        }

        Recipe recipe = selectedRecipe;

        HBoxContainer header = new();
        header.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>(recipe.OutputIconPath),
            CustomMinimumSize = new Vector2(48, 48),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        });
        Label nameLabel = new() { Text = recipe.Name, VerticalAlignment = VerticalAlignment.Center };
        nameLabel.AddThemeFontSizeOverride("font_size", 20);
        header.AddChild(nameLabel);
        recipeDetailContainer.AddChild(header);

        foreach (KeyValuePair<ItemType, int> ingredient in recipe.Ingredients)
        {
            int have = inventoryService.Counts.GetValueOrDefault(ingredient.Key);
            bool satisfied = have >= ingredient.Value;

            PanelContainer box = new();
            box.AddThemeStyleboxOverride("panel", UiStyles.CreateBoxStyle(false));

            Label ingredientLabel = new() { Text = $"{ingredient.Key}: {have}/{ingredient.Value}" };

            if (!satisfied)
            {
                ingredientLabel.AddThemeColorOverride("font_color", new Color(0.85f, 0.4f, 0.4f));
            }

            box.AddChild(ingredientLabel);
            recipeDetailContainer.AddChild(box);
        }

        bool canCraft = craftingService.CanCraft(recipe);

        Button craftButton = new()
        {
            Text = recipe.OutputKind == RecipeOutputKind.Object ? "Craft & Place" : "Craft",
            Disabled = !canCraft,
        };
        craftButton.Pressed += () => OnCraftPressed(recipe);
        recipeDetailContainer.AddChild(craftButton);
    }

    private void OnCraftPressed(Recipe recipe)
    {
        if (!craftingService.CanCraft(recipe))
        {
            return;
        }

        if (recipe.OutputKind == RecipeOutputKind.Item)
        {
            craftingService.ConsumeIngredients(recipe);
            inventoryService.AddItems(recipe.OutputItemType!.Value, recipe.OutputItemCount);
            RefreshDetail();
        }
        else
        {
            PlacementRequested?.Invoke(recipe);
        }
    }
}
