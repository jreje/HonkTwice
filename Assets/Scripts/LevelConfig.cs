using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Memory Game/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Min(1)] public int rows = 4;
    [Min(1)] public int columns = 4;
    public float spacing = 0.25f;
    public List<MemoryGrid.TileFace> pairFaces = new List<MemoryGrid.TileFace>();
    public MemoryGrid.TileFace oddTileFace;
    public int maxMistakes = 4; // optional: use from the controller if you want per-level difficulty
}