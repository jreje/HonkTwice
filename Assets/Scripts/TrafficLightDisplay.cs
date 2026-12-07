using UnityEngine;
using TMPro;

public class TrafficLightDisplay : MonoBehaviour
{
    public MemoryGameController controller;
    public MemoryGrid grid;

    [Tooltip("Which level this light belongs to (0 = level 1).")]
    public int levelIndex = 0;

    [Header("Lights")]
    public Renderer redLight;
    public Renderer greenLight;
    public Material redOn, redOff, greenOn, greenOff;

    [Header("Sign")]
    public TMP_Text counter;

    bool solved;
    int remainingAtSolve;

    void Start() // Start, so this runs after the controller registers its own reset listener
    {
        if (controller == null) controller = FindFirstObjectByType<MemoryGameController>();
        if (grid == null) grid = FindFirstObjectByType<MemoryGrid>();

        controller.onMismatch.AddListener(Refresh);
        controller.onSolved.AddListener(OnSolved);
        grid.onGridBuilt.AddListener(Refresh);
        Refresh();
    }

    void OnDestroy()
    {
        if (controller != null)
        {
            controller.onMismatch.RemoveListener(Refresh);
            controller.onSolved.RemoveListener(OnSolved);
        }
        if (grid != null) grid.onGridBuilt.RemoveListener(Refresh);
    }

    void OnSolved()
    {
        if (solved || grid.CurrentLevel != levelIndex) return;
        solved = true; // latch: stays green after the controller resets for the next level
        remainingAtSolve = Mathf.Max(0, controller.maxMistakes - controller.Mistakes);
        Refresh();
    }

    public void Refresh()
    {
        redLight.sharedMaterial = solved ? redOff : redOn;
        greenLight.sharedMaterial = solved ? greenOn : greenOff;

        if (solved)
            counter.text = remainingAtSolve.ToString();
        else if (grid.CurrentLevel == levelIndex)
            counter.text = Mathf.Max(0, controller.maxMistakes - controller.Mistakes).ToString();
        else if (levelIndex >= 0 && levelIndex < grid.levels.Count)
            counter.text = grid.levels[levelIndex].maxMistakes.ToString();
        else
            counter.text = controller.maxMistakes.ToString();
    }

    // Call this if you let players restart from level 1.
    public void ResetDisplay() { solved = false; Refresh(); }
}