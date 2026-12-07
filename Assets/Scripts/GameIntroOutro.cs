using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameIntroOutro : MonoBehaviour
{
    public GameObject introPanel;
    public GameObject outroPanel;
    public GridReveal gridReveal;      // the GridReveal object in the scene
    public float distance = 2f;        // how far in front of the player the panels appear
    public float outroDelay = 2f;      // lets the player see the solved grid first

    bool introActive, outroActive;

    IEnumerator Start()
    {
        outroPanel.SetActive(false);
        introPanel.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        PlaceInFront(introPanel.transform);
        introActive = true;
    }

    void Update()
    {
        if (!OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger)) return;

        if (introActive) StartGame();
        else if (outroActive) Replay();
    }

    void StartGame()
    {
        introActive = false;
        introPanel.SetActive(false);
        if (gridReveal != null) gridReveal.Reveal();   // grid rises into view
    }

    // Hook this to MemoryGameController > On Solved
    public void ShowOutro() => StartCoroutine(OutroRoutine());

    IEnumerator OutroRoutine()
    {
        yield return new WaitForSeconds(outroDelay);
        outroPanel.SetActive(true);
        PlaceInFront(outroPanel.transform);
        outroActive = true;
    }

    void Replay() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    void PlaceInFront(Transform panel)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 fwd = cam.transform.forward;
        fwd.y = 0;
        fwd.Normalize();
        panel.position = cam.transform.position + fwd * distance;
        panel.rotation = Quaternion.LookRotation(fwd);
    }
}
