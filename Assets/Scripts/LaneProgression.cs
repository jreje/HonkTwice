using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Runs the lane-by-lane flow:
///   play level N at stop N -> solve it -> player is moved to stop N+1 (automatically, or by teleporting
///   themselves if Auto Move is off) -> grid is placed in front of them and loads level N+1.
/// After the last level, the player is moved to the final stop (e.g. "Teleport Hotspot End") and the game is won.
///
/// Stops, in order:
///   0 Teleport Hotspot Start          - level 1 (player starts here)
///   1 Teleport Hotspot Checkpoint     - level 2
///   2 Teleport Hotspot Checkpoint (1) - level 3
///   3 Teleport Hotspot End            - game won
///
/// Uses the existing GridPlacer.Place() and MemoryGrid.LoadLevel() - no changes to those scripts.
/// </summary>
public class LaneProgression : MonoBehaviour
{
    [System.Serializable]
    public class Stop
    {
        [Tooltip("The hotspot root object. Its position is where the player ends up.")]
        public Transform hotspot;
        [Tooltip("Optional: the hotspot's '[BuildingBlock] Teleport Interactable' child. Only used when Auto Move is off.")]
        public GameObject teleportInteractable;
    }

    [Header("References")]
    public MemoryGrid grid;
    public MemoryGameController controller;
    public GridPlacer placer;
    [Tooltip("The XR camera: [BuildingBlock] Camera Rig -> TrackingSpace -> CenterEyeAnchor.")]
    public Transform head;
    [Tooltip("The object to move: [BuildingBlock] Camera Rig (the root).")]
    public Transform playerRig;

    [Header("Lanes")]
    public Stop[] stops;

    [Header("Grid placement")]
    [Tooltip("Place the grid again this many seconds after start, once head tracking has its real height. 0 = off.")]
    public float initialPlaceDelay = 0.5f;

    [Header("Moving between lanes")]
    [Tooltip("On: the player is moved to the next stop automatically after solving a level.\nOff: the next hotspot is unlocked and the player teleports there themselves.")]
    public bool autoMove = true;
    [Tooltip("Seconds after solving before the player is moved (lets them see the finished grid).")]
    public float moveDelay = 2f;
    [Tooltip("Also turn the player to face the hotspot's forward (blue arrow) direction.")]
    public bool faceHotspotDirection = false;
    [Tooltip("Manual mode only: how close (meters, ignoring height) the head must get to a hotspot to count as arrived.")]
    public float arriveRadius = 0.75f;

    [Header("Events")]
    public UnityEvent onLevelSolved;    // e.g. car-driving-past sound
    public UnityEvent onMoved;          // fires after the player arrives at a new lane
    public UnityEvent onGameWon;        // e.g. win screen

    int currentStop = 0;
    int waitingForStop = -1;   // manual mode: stop the player must teleport to
    bool moving;

    IEnumerator Start()
    {
        // All hotspots off; the player starts at stop 0 and plays level 1 there.
        foreach (var s in stops)
            if (s.teleportInteractable != null) s.teleportInteractable.SetActive(false);

        ApplyLevelRules(0);
        if (controller != null) controller.onSolved.AddListener(HandleSolved);

        // GridPlacer places the grid one frame in, which can be before the headset/simulator
        // reports standing height. Place it again once tracking has settled.
        if (initialPlaceDelay > 0f && placer != null)
        {
            yield return new WaitForSeconds(initialPlaceDelay);
            placer.Place();
        }
    }

    void HandleSolved()
    {
        onLevelSolved?.Invoke();

        int next = currentStop + 1;
        if (next >= stops.Length)
        {
            onGameWon?.Invoke();   // no more stops
            return;
        }

        if (autoMove)
        {
            if (!moving) StartCoroutine(AutoMoveRoutine(next));
        }
        else
        {
            if (stops[next].teleportInteractable != null) stops[next].teleportInteractable.SetActive(true);
            waitingForStop = next;
        }
    }

    // ---------- Automatic move ----------

    IEnumerator AutoMoveRoutine(int stopIndex)
    {
        moving = true;
        yield return new WaitForSeconds(moveDelay);

        MovePlayerTo(stops[stopIndex].hotspot);
        yield return null;          // let the new head position settle for one frame

        Arrive(stopIndex);
        moving = false;
    }

    void MovePlayerTo(Transform target)
    {
        if (playerRig == null || head == null || target == null)
        {
            Debug.LogError($"{name}: assign Player Rig, Head and every stop's Hotspot.", this);
            return;
        }

        // Optionally turn so the head faces the hotspot's forward direction.
        if (faceHotspotDirection)
        {
            float headYaw = Vector3.SignedAngle(Vector3.forward, Vector3.ProjectOnPlane(head.forward, Vector3.up), Vector3.up);
            float targetYaw = target.eulerAngles.y;
            playerRig.RotateAround(head.position, Vector3.up, targetYaw - headYaw);
        }

        // Move the rig so the HEAD (not the rig's center) lands on the hotspot. Keep the rig's height.
        Vector3 headOffset = head.position - playerRig.position;
        headOffset.y = 0f;
        Vector3 newPos = target.position - headOffset;
        newPos.y = playerRig.position.y;
        playerRig.position = newPos;
    }

    // ---------- Manual teleport (autoMove off) ----------

    void Update()
    {
        if (autoMove || waitingForStop < 0 || head == null) return;

        Vector3 a = head.position, b = stops[waitingForStop].hotspot.position;
        a.y = b.y = 0f;
        if (Vector3.Distance(a, b) <= arriveRadius) Arrive(waitingForStop);
    }

    // ---------- Shared ----------

    void Arrive(int stopIndex)
    {
        waitingForStop = -1;
        currentStop = stopIndex;
        if (stops[stopIndex].teleportInteractable != null) stops[stopIndex].teleportInteractable.SetActive(false);
        onMoved?.Invoke();

        int level = stopIndex;   // stop N plays level N
        if (grid != null && level < grid.levels.Count)
        {
            ApplyLevelRules(level);
            grid.LoadLevel(level);   // switch to the new level...
            placer.Place();          // ...then place the grid in front of the player (Place reloads CurrentLevel)
        }
        else
        {
            if (grid != null) grid.ClearGrid();   // final stop: no more grids
            onGameWon?.Invoke();
        }
    }

    // Uses each LevelConfig's maxMistakes for the controller.
    void ApplyLevelRules(int level)
    {
        if (grid == null || controller == null || level >= grid.levels.Count) return;
        controller.maxMistakes = grid.levels[level].maxMistakes;
    }

    // ---------- Editor testing ----------

    [ContextMenu("Test: Solve Current Level")]
    void TestSolve() => HandleSolved();

    [ContextMenu("Test: Jump To Next Stop Now")]
    void TestJump()
    {
        int next = currentStop + 1;
        if (next >= stops.Length) { Debug.Log("Already at the last stop."); return; }
        MovePlayerTo(stops[next].hotspot);
        Arrive(next);
    }
}