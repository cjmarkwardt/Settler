namespace Settler.Gameplay;

/// <summary>
/// A basic WASD-and-mouse-look first person character controller.
/// </summary>
internal sealed partial class FirstPersonController : CharacterBody3D
{
    private const float Speed = 5f;
    private const float JumpVelocity = 4.5f;
    private const float MouseSensitivityScale = 0.003f;
    private const float MinPitchRadians = -1.4f;
    private const float MaxPitchRadians = 1.4f;
    private const float InteractionRange = 3.5f;

    private ISettingsService settingsService = null!;
    private Camera3D camera = null!;
    private float pitch;

    /// <summary>
    /// Gets or sets a value indicating whether the controller responds to movement and look input.
    /// </summary>
    /// <remarks>Disabled while the pause menu is open.</remarks>
    internal bool InputEnabled { get; set; } = true;

    /// <summary>
    /// Gets the player's first-person camera.
    /// </summary>
    internal Camera3D Camera => camera;

    /// <summary>
    /// Gets the world item pickup the player is currently looking at within interaction range,
    /// if any. Updated every physics frame.
    /// </summary>
    internal WorldItemPickup? LookedAtPickup { get; private set; }

    /// <summary>
    /// Gets or sets the horizontal look rotation, in radians.
    /// </summary>
    internal float Yaw
    {
        get => Rotation.Y;
        set
        {
            Vector3 rotation = Rotation;
            rotation.Y = value;
            Rotation = rotation;
        }
    }

    /// <summary>
    /// Gets or sets the vertical look rotation, in radians, clamped to avoid over-rotating.
    /// </summary>
    internal float Pitch
    {
        get => pitch;
        set
        {
            pitch = Mathf.Clamp(value, MinPitchRadians, MaxPitchRadians);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = pitch;
            camera.Rotation = cameraRotation;
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        settingsService = ServiceLocator.Provider.GetRequiredService<ISettingsService>();
        camera = GetNode<Camera3D>("Camera3D");
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (!InputEnabled || Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            return;
        }

        if (@event is InputEventMouseMotion mouseMotion)
        {
            float sensitivity = settingsService.Current.Gameplay.MouseSensitivity * MouseSensitivityScale;
            float pitchDelta = mouseMotion.Relative.Y * sensitivity;

            Yaw -= mouseMotion.Relative.X * sensitivity;
            Pitch += settingsService.Current.Gameplay.InvertMouseY ? pitchDelta : -pitchDelta;
        }
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        if (!InputEnabled)
        {
            LookedAtPickup = null;
            return;
        }

        LookedAtPickup = RaycastForPickup();

        Vector3 velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y -= (float)(ProjectSettings.GetSetting("physics/3d/default_gravity").AsDouble() * delta);
        }

        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        Vector3 direction = (Transform.Basis * new Vector3(inputDirection.X, 0, inputDirection.Y)).Normalized();

        if (direction.LengthSquared() > 0.0001f)
        {
            velocity.X = direction.X * Speed;
            velocity.Z = direction.Z * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
            velocity.Z = Mathf.MoveToward(velocity.Z, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    /// <summary>
    /// Collects the item the player is currently looking at, if any.
    /// </summary>
    internal void TryInteract() => RaycastForPickup()?.Collect();

    private WorldItemPickup? RaycastForPickup()
    {
        Vector3 origin = camera.GlobalPosition;
        Vector3 to = origin - (camera.GlobalTransform.Basis.Z * InteractionRange);

        PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(origin, to);
        query.CollisionMask = WorldItemPickupFactory.ItemCollisionLayer;
        query.CollideWithAreas = true;
        query.CollideWithBodies = false;

        Godot.Collections.Dictionary result = GetWorld3D().DirectSpaceState.IntersectRay(query);

        return result.Count > 0 && result["collider"].As<GodotObject>() is WorldItemPickup pickup ? pickup : null;
    }
}
