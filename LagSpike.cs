using UnityEngine;

public class LagSpike : MonoBehaviour
{
    private string loadingScreenName = "♦ Loading Screen";
    public GameObject loadingScreen;

    [Tooltip("Threshold in seconds for what counts as a lag spike (e.g. 0.1 = 100 ms)")]
    public float lagThreshold = 0.1f;

    [Tooltip("How long the loading screen stays on after a lag spike, in seconds")]
    public float displayDuration = 1.0f;

    private float lagTimer = 0f;

    void Start()
    {
        if (loadingScreen == null && !string.IsNullOrEmpty(loadingScreenName))
        {
            loadingScreen = GameObjectFinder.FindInactive(loadingScreenName);
            if (loadingScreen == null)
            {
                Debug.LogWarning($"LagSpike: No GameObject named '{loadingScreenName}' was found in the scene.");
            }
        }
    }

    void Update()
    {
        if (Time.deltaTime > lagThreshold)
        {
            lagTimer = displayDuration;
            if (loadingScreen != null)
                loadingScreen.SetActive(true);
        }

        if (lagTimer > 0)
        {
            lagTimer -= Time.unscaledDeltaTime;

            if (lagTimer <= 0f && loadingScreen != null)
                loadingScreen.SetActive(false);
        }
    }
}
