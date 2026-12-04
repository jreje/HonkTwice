using UnityEngine;

public class CarRowPlacer : MonoBehaviour
{
    public GameObject[] carPrefabs;          // each prefab is used twice (pairs)
    public int carCount = 6;                 // keep even
    public Transform player;                 // the Camera Rig
    public float distanceFromPlayer = 6f;    // how far ahead of the player
    public float spacing = 3f;               // distance between car centers
    public float sideOffset = 0f;            // shift row left/right
    public float groundY = 0.1f;             // road surface height
    public float carYawRelativeToPlayer = 0f; // 0 = facing player, 90 = side-on

    [ContextMenu("Place Cars")]
    public void PlaceCars()
    {
#if UNITY_EDITOR
        if (player == null || carPrefabs == null || carPrefabs.Length == 0)
        {
            Debug.LogWarning("Assign Player and at least one Car Prefab.");
            return;
        }

        if (carCount % 2 != 0 || carPrefabs.Length < carCount / 2)
        {
            Debug.LogWarning("Car Count must be even, with one Car Prefab per pair (6 cars = 3 prefabs).");
            return;
        }

        // Check every slot before deleting the old row
        for (int i = 0; i < carPrefabs.Length; i++)
        {
            if (carPrefabs[i] == null || !UnityEditor.PrefabUtility.IsPartOfPrefabAsset(carPrefabs[i]))
            {
                Debug.LogWarning("Car Prefabs Element " + i + " is empty or not a prefab from the Project window.");
                return;
            }
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
            UnityEditor.Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);

        // Build the pairs, then shuffle them
        int[] order = new int[carCount];
        for (int i = 0; i < carCount; i++)
            order[i] = i / 2;

        for (int i = carCount - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }

        Vector3 fwd = player.forward;
        fwd.y = 0;
        fwd.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, fwd);
        float totalWidth = (carCount - 1) * spacing;

        for (int i = 0; i < carCount; i++)
        {
            float lateral = -totalWidth / 2f + i * spacing + sideOffset;
            Vector3 pos = player.position + fwd * distanceFromPlayer + right * lateral;
            pos.y = groundY;

            var car = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(carPrefabs[order[i]], transform);
            car.transform.position = pos;
            car.transform.rotation = Quaternion.LookRotation(-fwd) * Quaternion.Euler(0, carYawRelativeToPlayer, 0);
            UnityEditor.Undo.RegisterCreatedObjectUndo(car, "Place Cars");
        }
#endif
    }
}