namespace Settler.UI.Inventory;

/// <summary>
/// Shows the items the player has collected as a grid of slots, each with a count badge, a
/// hover tooltip, and a right-click context menu to drop or destroy the stack.
/// </summary>
internal sealed partial class InventoryPanelController : Control
{
    private const int SlotSize = 72;
    private const int IconSize = 40;

    private IInventoryService inventoryService = null!;
    private GridContainer grid = null!;
    private PopupMenu contextMenu = null!;
    private ItemType? contextItemType;

    /// <summary>
    /// Raised when the player chooses to drop an item stack back into the world.
    /// </summary>
    internal event Action<ItemType>? DropRequested;

    /// <summary>
    /// Raised when the player chooses to permanently destroy an item stack.
    /// </summary>
    internal event Action<ItemType>? DestroyRequested;

    /// <inheritdoc />
    public override void _Ready()
    {
        inventoryService = ServiceLocator.Provider.GetRequiredService<IInventoryService>();

        grid = GetNode<GridContainer>("%Grid");

        contextMenu = new PopupMenu();
        contextMenu.AddItem("Drop", 0);
        contextMenu.AddItem("Destroy", 1);
        contextMenu.IdPressed += OnContextMenuIdPressed;
        AddChild(contextMenu);
    }

    /// <summary>
    /// Rebuilds the item grid from the current inventory contents.
    /// </summary>
    internal void Refresh()
    {
        foreach (Node child in grid.GetChildren())
        {
            child.QueueFree();
        }

        foreach (KeyValuePair<ItemType, int> entry in inventoryService.Counts)
        {
            if (entry.Value > 0)
            {
                grid.AddChild(BuildSlot(entry.Key, entry.Value));
            }
        }
    }

    private Control BuildSlot(ItemType itemType, int count)
    {
        PanelContainer slot = new()
        {
            CustomMinimumSize = new Vector2(SlotSize, SlotSize),
            TooltipText = itemType.ToString(),
            MouseFilter = MouseFilterEnum.Stop,
        };
        slot.AddThemeStyleboxOverride("panel", UiStyles.CreateSlotStyle());
        slot.GuiInput += @event => OnSlotGuiInput(@event, itemType);

        CenterContainer center = new();
        slot.AddChild(center);

        TextureRect icon = new()
        {
            CustomMinimumSize = new Vector2(IconSize, IconSize),
            Texture = WorldItemPickupFactory.GetIcon(itemType),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        center.AddChild(icon);

        if (count > 1)
        {
            Label badge = new()
            {
                Text = count.ToString(CultureInfo.InvariantCulture),
                MouseFilter = MouseFilterEnum.Ignore,
                HorizontalAlignment = HorizontalAlignment.Right,
                AnchorLeft = 0f,
                AnchorRight = 1f,
                AnchorTop = 1f,
                AnchorBottom = 1f,
                OffsetTop = -20,
                OffsetRight = -4,
            };
            slot.AddChild(badge);
        }

        return slot;
    }

    private void OnSlotGuiInput(InputEvent @event, ItemType itemType)
    {
        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true })
        {
            return;
        }

        contextItemType = itemType;
        contextMenu.Popup(new Rect2I((Vector2I)GetGlobalMousePosition(), Vector2I.Zero));
    }

    private void OnContextMenuIdPressed(long id)
    {
        if (contextItemType is not ItemType itemType)
        {
            return;
        }

        if (id == 0)
        {
            DropRequested?.Invoke(itemType);
        }
        else if (id == 1)
        {
            DestroyRequested?.Invoke(itemType);
        }
    }
}
