namespace Settler.Gameplay;

/// <summary>
/// Loads and normalizes the imported 3D models used to decorate the world, so models of
/// differing native scale can be placed at a consistent, predictable world-space size.
/// </summary>
internal static class ModelLibrary
{
    /// <summary>
    /// Instantiates the model at <paramref name="resourcePath"/>, uniformly scaled so it is
    /// exactly <paramref name="targetHeight"/> tall (its Y-axis extent), and repositioned so its
    /// base sits at local origin and it is horizontally centered. The returned node's own
    /// transform is left at identity, so callers can freely position and rotate it afterward.
    /// </summary>
    /// <param name="resourcePath">The <c>res://</c> path to the model to instantiate.</param>
    /// <param name="targetHeight">The desired world-space height, in meters.</param>
    /// <returns>A wrapper node containing the normalized model.</returns>
    internal static Node3D CreateNormalizedInstance(string resourcePath, float targetHeight) =>
        CreateNormalizedInstance(resourcePath, targetHeight, useLargestAxis: false);

    /// <summary>
    /// Instantiates the model at <paramref name="resourcePath"/>, uniformly scaled so its
    /// largest axis (whichever of width, height, or depth is greatest) is exactly
    /// <paramref name="targetSize"/>, and repositioned so its base sits at local origin and it is
    /// horizontally centered. Use this instead of <see cref="CreateNormalizedInstance(string, float)"/>
    /// for models that aren't reliably tallest along their Y axis (e.g. flat or wide props), so
    /// their overall footprint never exceeds the target size in any dimension.
    /// </summary>
    /// <param name="resourcePath">The <c>res://</c> path to the model to instantiate.</param>
    /// <param name="targetSize">The desired world-space size of the model's largest axis, in meters.</param>
    /// <returns>A wrapper node containing the normalized model.</returns>
    internal static Node3D CreateNormalizedInstanceBySize(string resourcePath, float targetSize) =>
        CreateNormalizedInstance(resourcePath, targetSize, useLargestAxis: true);

    private static Node3D CreateNormalizedInstance(string resourcePath, float target, bool useLargestAxis)
    {
        Node3D model = GD.Load<PackedScene>(resourcePath).Instantiate<Node3D>();
        Aabb? bounds = ComputeAabb(model, Transform3D.Identity);

        if (bounds is Aabb value)
        {
            float referenceSize = useLargestAxis
                ? Mathf.Max(value.Size.X, Mathf.Max(value.Size.Y, value.Size.Z))
                : value.Size.Y;

            if (referenceSize > 0.0001f)
            {
                float scale = target / referenceSize;
                Vector3 center = value.Position + (value.Size / 2f);

                model.Scale = new Vector3(scale, scale, scale);
                model.Position = new Vector3(-center.X * scale, -value.Position.Y * scale, -center.Z * scale);
            }
        }

        Node3D wrapper = new();
        wrapper.AddChild(model);
        return wrapper;
    }

    private static Aabb? ComputeAabb(Node node, Transform3D parentTransform)
    {
        Transform3D transform = node is Node3D node3D ? parentTransform * node3D.Transform : parentTransform;
        Aabb? result = null;

        if (node is MeshInstance3D { Mesh: not null } meshInstance)
        {
            result = transform * meshInstance.Mesh.GetAabb();
        }

        foreach (Node child in node.GetChildren())
        {
            Aabb? childAabb = ComputeAabb(child, transform);

            if (childAabb is Aabb childValue)
            {
                result = result is Aabb existing ? existing.Merge(childValue) : childValue;
            }
        }

        return result;
    }
}
