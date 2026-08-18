namespace Settler.Gameplay;

/// <summary>
/// A procedurally generated ground with flat, hilly, and mountainous regions, plus a starting
/// crater. Both the render mesh and the collision heightfield are sampled from the same noise
/// instances, so they always match, and a fixed seed keeps the terrain identical between
/// sessions so saved player positions stay valid across loads. The ground is textured with a
/// grass/dirt blend driven by slope and proximity to the crater and boulders.
/// </summary>
internal sealed partial class Terrain : StaticBody3D
{
    private const int Resolution = 160;
    private const float CellSize = 2f;
    private const float WorldSize = Resolution * CellSize;

    private const float NoiseFrequency = 0.025f;
    private const int NoiseSeed = 1337;

    private const float FlatAmplitude = 0.6f;
    private const float HillyAmplitude = 5f;
    private const float MountainAmplitude = 20f;
    private const float RegionFrequency = 0.006f;
    private const float RegionFlatEdge0 = -1f;
    private const float RegionFlatEdge1 = -0.15f;
    private const float RegionMountainEdge0 = 0.2f;
    private const float RegionMountainEdge1 = 0.65f;

    private const float MountainDetailFrequency = 0.035f;
    private const float MountainDetailAmplitude = 6f;

    private const float CraterRadius = 12f;
    private const float CraterDepth = 4f;
    private const float CraterRimWidth = 4f;
    private const float CraterRimHeight = 1.5f;

    private const float SlopeGrassEdge = 0.5f;
    private const float SlopeDirtEdge = 2f;
    private const float CraterDirtInnerRadius = CraterRadius + CraterRimWidth - 2f;
    private const float CraterDirtOuterRadius = CraterRadius + CraterRimWidth + 4f;

    private const int BlendMapSize = 512;
    private const float TextureTileSize = 3f;

    private FastNoiseLite noise = null!;
    private FastNoiseLite regionNoise = null!;
    private FastNoiseLite mountainDetailNoise = null!;
    private byte[] blendData = null!;
    private ImageTexture blendTexture = null!;

    /// <summary>
    /// Samples the generated terrain's height at the given world X/Z coordinates, including
    /// regional flat/hilly/mountainous variation and the starting crater carved around the
    /// origin.
    /// </summary>
    /// <param name="worldX">The world-space X coordinate.</param>
    /// <param name="worldZ">The world-space Z coordinate.</param>
    /// <returns>The terrain's height, in world units, at that coordinate.</returns>
    internal float SampleHeight(float worldX, float worldZ)
    {
        float region = regionNoise.GetNoise2D(worldX, worldZ);
        float amplitude = SampleAmplitude(region);
        float mountainWeight = SampleMountainWeight(region);
        float mountainDetail = mountainWeight <= 0.001f
            ? 0f
            : RoundRidge(mountainDetailNoise.GetNoise2D(worldX, worldZ)) * MountainDetailAmplitude * mountainWeight;

        return (noise.GetNoise2D(worldX, worldZ) * amplitude) + mountainDetail + SampleCraterOffset(worldX, worldZ);
    }

    /// <summary>
    /// Marks a soft circular patch of ground around the given world position as dirt, used to
    /// bare the ground around placed boulders. Call <see cref="FinalizeBlendMap"/> once all
    /// patches have been painted to push the changes to the terrain's material.
    /// </summary>
    /// <param name="worldPosition">The world-space center of the patch.</param>
    /// <param name="radius">The radius, in world units, of the fully-dirt inner patch.</param>
    internal void PaintDirtPatch(Vector3 worldPosition, float radius)
    {
        float pixelsPerUnit = BlendMapSize / WorldSize;
        float centerX = ((worldPosition.X / WorldSize) + 0.5f) * BlendMapSize;
        float centerY = ((worldPosition.Z / WorldSize) + 0.5f) * BlendMapSize;
        float radiusPixels = radius * pixelsPerUnit;
        float featherPixels = radiusPixels * 0.6f;

        int minX = Math.Max(0, (int)(centerX - radiusPixels - featherPixels));
        int maxX = Math.Min(BlendMapSize - 1, (int)(centerX + radiusPixels + featherPixels));
        int minY = Math.Max(0, (int)(centerY - radiusPixels - featherPixels));
        int maxY = Math.Min(BlendMapSize - 1, (int)(centerY + radiusPixels + featherPixels));

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                float dx = x - centerX;
                float dy = y - centerY;
                float pixelDistance = Mathf.Sqrt((dx * dx) + (dy * dy));
                float dirtWeight = 1f - SmoothStepRange(radiusPixels, radiusPixels + featherPixels, pixelDistance);

                int index = (y * BlendMapSize) + x;
                byte candidate = (byte)Mathf.Clamp(dirtWeight * 255f, 0f, 255f);
                blendData[index] = (byte)Math.Max(blendData[index], candidate);
            }
        }
    }

    /// <summary>
    /// Pushes any patches painted via <see cref="PaintDirtPatch"/> to the terrain's material.
    /// </summary>
    internal void FinalizeBlendMap()
    {
        Image image = Image.CreateFromData(BlendMapSize, BlendMapSize, false, Image.Format.R8, blendData);
        blendTexture.Update(image);
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        noise = new FastNoiseLite { NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin, Seed = NoiseSeed, Frequency = NoiseFrequency, FractalOctaves = 1 };
        regionNoise = new FastNoiseLite { NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin, Seed = NoiseSeed + 1, Frequency = RegionFrequency, FractalOctaves = 1 };
        mountainDetailNoise = new FastNoiseLite
        {
            NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin,
            Seed = NoiseSeed + 2,
            Frequency = MountainDetailFrequency,
            FractalType = FastNoiseLite.FractalTypeEnum.Ridged,
            FractalOctaves = 1,
        };

        int sideVertexCount = Resolution + 1;
        float[,] heights = GenerateHeights(sideVertexCount);

        MeshInstance3D meshInstance = new() { Mesh = BuildMesh(sideVertexCount, heights) };
        meshInstance.SetSurfaceOverrideMaterial(0, BuildTerrainMaterial());
        AddChild(meshInstance);

        CollisionShape3D collisionShape = new()
        {
            Shape = BuildCollisionShape(sideVertexCount, heights),
            Scale = new Vector3(CellSize, 1f, CellSize),
        };
        AddChild(collisionShape);
    }

    private static float SampleAmplitude(float region)
    {
        float flatToHilly = SmoothStepRange(RegionFlatEdge0, RegionFlatEdge1, region);
        float amplitude = Mathf.Lerp(FlatAmplitude, HillyAmplitude, flatToHilly);
        return Mathf.Lerp(amplitude, MountainAmplitude, SampleMountainWeight(region));
    }

    private static float SampleMountainWeight(float region) => SmoothStepRange(RegionMountainEdge0, RegionMountainEdge1, region);

    private float SampleCraterOffset(float worldX, float worldZ)
    {
        float distance = new Vector2(worldX, worldZ).Length();

        float bowlWeight = SmoothStepRange(CraterRadius, 0f, distance);
        float bowl = -CraterDepth * bowlWeight;

        float rimWeight = SmoothStep(Mathf.Clamp(1f - (Mathf.Abs(distance - CraterRadius) / CraterRimWidth), 0f, 1f));
        float rim = CraterRimHeight * rimWeight;

        return bowl + rim;
    }

    private float SampleSlope(float worldX, float worldZ)
    {
        const float epsilon = 1f;
        float heightCenter = SampleHeight(worldX, worldZ);
        float gradientX = (SampleHeight(worldX + epsilon, worldZ) - heightCenter) / epsilon;
        float gradientZ = (SampleHeight(worldX, worldZ + epsilon) - heightCenter) / epsilon;

        return Mathf.Sqrt((gradientX * gradientX) + (gradientZ * gradientZ));
    }

    private float SampleGroundBlend(float worldX, float worldZ)
    {
        float slopeBlend = SmoothStepRange(SlopeGrassEdge, SlopeDirtEdge, SampleSlope(worldX, worldZ));

        float distanceFromCraterCenter = new Vector2(worldX, worldZ).Length();
        float craterDirt = 1f - SmoothStepRange(CraterDirtInnerRadius, CraterDirtOuterRadius, distanceFromCraterCenter);

        return Mathf.Max(slopeBlend, craterDirt);
    }

    private static float SmoothStep(float t) => t * t * (3f - (2f * t));

    // Ridged noise folds each octave into a hard V-shaped cusp at its crest, which reads as an
    // unnaturally sharp spike once amplified into terrain height. Running the raw [0, 1] ridged
    // value back through SmoothStep flattens its derivative at both the crest and the valley
    // floor, rounding off the cusp without changing where ridges fall.
    private static float RoundRidge(float ridgedValue) => SmoothStep(Mathf.Clamp(ridgedValue, 0f, 1f));

    private static float SmoothStepRange(float edge0, float edge1, float x) => SmoothStep(Mathf.Clamp((x - edge0) / (edge1 - edge0), 0f, 1f));

    private ShaderMaterial BuildTerrainMaterial()
    {
        blendData = BuildInitialBlendData();

        Image image = Image.CreateFromData(BlendMapSize, BlendMapSize, false, Image.Format.R8, blendData);
        blendTexture = ImageTexture.CreateFromImage(image);

        ShaderMaterial material = new() { Shader = GD.Load<Shader>("res://Shaders/Terrain.gdshader") };
        material.SetShaderParameter("grass_texture", GD.Load<Texture2D>("res://Assets/terrain/grass.png"));
        material.SetShaderParameter("dirt_texture", GD.Load<Texture2D>("res://Assets/terrain/dirt.png"));
        material.SetShaderParameter("blend_map", blendTexture);
        material.SetShaderParameter("texture_tile_size", TextureTileSize);
        material.SetShaderParameter("blend_map_world_size", WorldSize);

        return material;
    }

    private byte[] BuildInitialBlendData()
    {
        byte[] data = new byte[BlendMapSize * BlendMapSize];

        for (int y = 0; y < BlendMapSize; y++)
        {
            float worldZ = ((y / (float)(BlendMapSize - 1)) - 0.5f) * WorldSize;

            for (int x = 0; x < BlendMapSize; x++)
            {
                float worldX = ((x / (float)(BlendMapSize - 1)) - 0.5f) * WorldSize;
                data[(y * BlendMapSize) + x] = (byte)Mathf.Clamp(SampleGroundBlend(worldX, worldZ) * 255f, 0f, 255f);
            }
        }

        return data;
    }

    private float[,] GenerateHeights(int sideVertexCount)
    {
        float[,] heights = new float[sideVertexCount, sideVertexCount];
        float half = (sideVertexCount - 1) / 2f;

        for (int z = 0; z < sideVertexCount; z++)
        {
            for (int x = 0; x < sideVertexCount; x++)
            {
                heights[x, z] = SampleHeight((x - half) * CellSize, (z - half) * CellSize);
            }
        }

        return heights;
    }

    private static Mesh BuildMesh(int sideVertexCount, float[,] heights)
    {
        SurfaceTool surfaceTool = new();
        surfaceTool.Begin(Mesh.PrimitiveType.Triangles);

        int cellCount = sideVertexCount - 1;
        float half = cellCount / 2f;

        for (int z = 0; z < cellCount; z++)
        {
            for (int x = 0; x < cellCount; x++)
            {
                Vector3 topLeft = VertexAt(x, z, heights, half);
                Vector3 topRight = VertexAt(x + 1, z, heights, half);
                Vector3 bottomLeft = VertexAt(x, z + 1, heights, half);
                Vector3 bottomRight = VertexAt(x + 1, z + 1, heights, half);

                surfaceTool.AddVertex(topLeft);
                surfaceTool.AddVertex(topRight);
                surfaceTool.AddVertex(bottomLeft);

                surfaceTool.AddVertex(topRight);
                surfaceTool.AddVertex(bottomRight);
                surfaceTool.AddVertex(bottomLeft);
            }
        }

        surfaceTool.Index();
        surfaceTool.GenerateNormals();
        return surfaceTool.Commit();
    }

    private static Vector3 VertexAt(int x, int z, float[,] heights, float half) =>
        new((x - half) * CellSize, heights[x, z], (z - half) * CellSize);

    private static HeightMapShape3D BuildCollisionShape(int sideVertexCount, float[,] heights)
    {
        float[] mapData = new float[sideVertexCount * sideVertexCount];

        for (int z = 0; z < sideVertexCount; z++)
        {
            for (int x = 0; x < sideVertexCount; x++)
            {
                mapData[(z * sideVertexCount) + x] = heights[x, z];
            }
        }

        return new HeightMapShape3D
        {
            MapWidth = sideVertexCount,
            MapDepth = sideVertexCount,
            MapData = mapData,
        };
    }
}
