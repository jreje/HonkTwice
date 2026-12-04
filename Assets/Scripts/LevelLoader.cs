using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the next level. Hook LoadNextLevel() to the grid's "solved" event
/// (e.g. MemoryGameController → On Solved).
/// Scenes must be added to File → Build Profiles → Scene List, in level order.
/// </summary>
public class LevelLoader : MonoBehaviour
{
    [Tooltip("Seconds to wait before loading, so the player sees the revealed tile.")]
    public float delay = 2f;

    [Tooltip("Optional: load this scene by name instead of the next one in the Scene List.")]
    public string nextSceneName = "";

    [Tooltip("Optional: plays when the level is complete (e.g. a car driving past).")]
    public AudioSource completeSound;

    bool loading;

    public void LoadNextLevel()
    {
        if (loading) return;
        loading = true;
        StartCoroutine(LoadRoutine());
    }

    IEnumerator LoadRoutine()
    {
        if (completeSound != null) completeSound.Play();
        yield return new WaitForSeconds(delay);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
            yield break;
        }

        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            Debug.Log("LevelLoader: no more levels in the Scene List — this was the last one.");
    }

    [ContextMenu("Load Next Level (test)")]
    void TestLoad() => LoadNextLevel();
}
