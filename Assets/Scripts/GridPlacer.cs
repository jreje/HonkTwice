using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MemoryGrid))]
public class GridPlacer : MonoBehaviour
{
    public Transform head;                 // the XR camera
    public float heightOffset = 0f;        // grid center height relative to the head

    MemoryGrid grid;

    void Awake() => grid = GetComponent<MemoryGrid>();

    IEnumerator Start()
    {
        yield return null;                 // let head tracking settle
        Place();
    }

    [ContextMenu("Place In Front Of Player")]
    public void Place()
    {
        Vector3 fwd = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 pos = head.position + fwd * grid.listenerDistance;
        pos.y = head.position.y + heightOffset;
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(fwd, Vector3.up));
        grid.BuildGrid();                  // rebuild so emitters land in the right spots
    }
}