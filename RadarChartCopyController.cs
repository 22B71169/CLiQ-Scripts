using naichilab;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RadarChartCopyController : MonoBehaviour
{
    public static RadarChartCopyController Instance;
    private GameObject Resultcontent;
    private RadarChartLineUGUI radarChartLineUGUI;
    private bool allowAttach = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnEnable()
    {
        if (SceneManager.GetActiveScene().name == "9_Result")
        {
            AttachToResultScene();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "9_Result")
        {
            allowAttach = true; 
            
            if (allowAttach)
            {
                gameObject.SetActive(true);
                AttachToResultScene();
            }
            else
            {
                Debug.Log("[RadarChartCopyController] allowAttach is false, staying persistent.");
            }
        }

        if (scene.name == "1a_Warning")
        {
            DestroyCopy();
        }
    }
    private void AttachToResultScene()
    {
        Resultcontent = GameObject.Find("ResultContent");
        if (Resultcontent == null)
        {
            Debug.LogWarning("[RadarChartCopyController] Could not find ResultContent in scene!");
            return;
        }

        transform.SetParent(null);
        transform.position = new Vector3(739f, 294.04f, 0f);
        transform.localScale = new Vector3(0.8400594f, 0.8400594f, 0.8400594f);
        transform.SetParent(Resultcontent.transform, false);

        radarChartLineUGUI = GetComponentInChildren<RadarChartLineUGUI>(true);
        if (radarChartLineUGUI != null)
        {
            radarChartLineUGUI.color = Color.white;
        }

        var resultAnim = FindObjectOfType<ResultAnim>();
        if (resultAnim != null)
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                resultAnim.SetRadarChart(canvasGroup);
            }
        }
    }

    public void DestroyCopy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Destroy(gameObject);
    }

    public void ReturnToPersistent(Transform persistentParent)
    {
        allowAttach = false; // prevent auto-attach next time
        transform.SetParent(persistentParent, false);
        transform.localPosition = Vector3.zero;
        transform.localScale = Vector3.one;
        Debug.Log("[RadarChartCopyController] Returned to persistent parent.");
    }
    
    public void EnableAttachAgain()
    {
        allowAttach = true;
    }
}
