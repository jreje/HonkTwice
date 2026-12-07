using UnityEngine;

[RequireComponent(typeof(MemoryGrid))]
public class GridPlacer : MonoBehaviour
{
    public Transform head;                 // the XR camera
    public float heightOffset = 0f;        // grid center height relative to the head

    MemoryGrid grid;

    void Awake() => grid = GetComponent<MemoryGrid>();

    [ContextMenu("Place In Front Of Player")]
    void PlaceCurrent() => Place(Mathf.Max(0, grid.CurrentLevel));

    public void Place(int level)
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;

        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 pos = head.position + fwd * grid.listenerDistance;
        pos.y = head.position.y + heightOffset;
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd, Vector3.up));
        grid.LoadLevel(level);
    }
}