using UnityEngine;

/// <summary>
/// Data holder for one tile in the grid. MemoryGrid fills this in when it spawns the tile.
/// No flipping or input logic lives here — that goes in a separate script on the same prefab
/// (e.g. TileFlipper.cs), which can read everything below. To play the tile's sound: tile.audioSource.Play()
///
/// Prefab layout:
///   Tile (GridTile, BoxCollider, AudioSource)
///     └ Visual            ← rotate this 180° on Y to flip
///         ├ Body          (thin cube)
///         ├ Back  (Quad)  pos (0,0,-0.011) rot (0,0,0)    – visible face down
///         └ Front (Quad)  pos (0,0, 0.011) rot (0,180,0)  – visible face up
/// The player stands on the grid's -Z side.
/// </summary>
public class GridTile : MonoBehaviour
{
    [Header("References (set on the prefab)")]
    [Tooltip("Child that should rotate when the tile flips.")]
    public Transform visual;
    [Tooltip("Renderer on the Front quad; gets this tile's image.")]
    public Renderer frontRenderer;
    [Tooltip("AudioSource for this tile's sound. For directional sounds it is swapped for a 'SoundEmitter' child placed left/right/etc. of the player.")]
    public AudioSource audioSource;

    // Filled in by MemoryGrid at spawn time
    public MemoryGrid Grid { get; private set; }
    public int Row { get; private set; }
    public int Column { get; private set; }
    /// <summary>Tiles with the same FaceId are a pair. -1 = the odd tile (escape car).</summary>
    public int FaceId { get; private set; } = -1;
    public bool IsOddTile => FaceId < 0;
    public Texture2D Image { get; private set; }
    public AudioClip Sound { get; private set; }
    public MemoryGrid.SoundDirection SoundDirection { get; private set; }

    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap"); // URP Lit/Unlit
    static readonly int MainTexId = Shader.PropertyToID("_MainTex"); // fallback
    MaterialPropertyBlock block;
    Transform emitter;

    public void Setup(MemoryGrid grid, int row, int column, int faceId, Texture2D image, AudioClip sound,
                      MemoryGrid.SoundDirection direction = MemoryGrid.SoundDirection.AtTile)
    {
        Grid = grid;
        Row = row;
        Column = column;
        FaceId = faceId;
        Image = image;
        Sound = sound;
        SoundDirection = direction;

        if (frontRenderer != null && image != null)
        {
            if (block == null) block = new MaterialPropertyBlock();
            frontRenderer.GetPropertyBlock(block);
            block.SetTexture(BaseMapId, image);
            block.SetTexture(MainTexId, image);
            frontRenderer.SetPropertyBlock(block);
        }

        if (audioSource == null) return;

        // Directional sound: play from a separate emitter placed relative to the player, not the tile.
        if (direction != MemoryGrid.SoundDirection.AtTile && grid != null)
        {
            audioSource = CreateEmitter(audioSource);
            emitter.position = grid.transform.TransformPoint(grid.GetSoundLocalPosition(direction));
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // full 3D
        audioSource.clip = sound;
    }

    AudioSource CreateEmitter(AudioSource template)
    {
        var go = new GameObject("SoundEmitter");
        go.transform.SetParent(transform, false);   // moves/destroys with the tile
        emitter = go.transform;

        var src = go.AddComponent<AudioSource>();
        src.outputAudioMixerGroup = template.outputAudioMixerGroup;
        src.volume = template.volume;
        src.pitch = template.pitch;
        src.spatialize = template.spatialize;       // keeps Meta/HRTF spatializer if enabled on the prefab
        src.rolloffMode = template.rolloffMode;
        src.minDistance = template.minDistance;
        src.maxDistance = template.maxDistance;
        src.dopplerLevel = 0f;                      // no pitch warble while the grid moves
        return src;
    }
}