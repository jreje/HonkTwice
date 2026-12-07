using System.IO;
using UnityEngine;

public class DebugFileLogger : MonoBehaviour
{
    public MemoryGameController controller;
    public MemoryGrid grid;
    string path;

    void Awake()
    {
        path = Path.Combine(Application.persistentDataPath, "honk_debug.txt");
        File.WriteAllText(path, $"Log started {System.DateTime.Now}\n");
        Application.logMessageReceived += OnLog;
    }

    void OnDestroy() => Application.logMessageReceived -= OnLog;

    void OnLog(string msg, string stack, LogType type)
    {
        string line = $"{Time.time:F2} [{type}] {msg}";
        if (type == LogType.Error || type == LogType.Exception) line += "\n" + stack;
        File.AppendAllText(path, line + "\n");
    }

    // Right-click the component > Dump State, or call it after reproducing the bug.
    [ContextMenu("Dump State")]
    public void Dump()
    {
        OnLog($"STATE busy={controller.IsBusy} solved={controller.IsSolved} mistakes={controller.Mistakes} " +
              $"level={grid.CurrentLevel} controllers={FindObjectsByType<MemoryGameController>(FindObjectsSortMode.None).Length} " +
              $"grids={FindObjectsByType<MemoryGrid>(FindObjectsSortMode.None).Length}", "", LogType.Log);
    }

    void Update()
    {
        // Press F9 in Play mode to dump state without opening the Inspector.
        if (UnityEngine.Input.GetKeyDown(KeyCode.F9)) Dump();
    }
}