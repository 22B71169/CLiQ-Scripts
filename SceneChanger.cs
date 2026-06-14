using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    public LogicalScene NextLogicalScene;

    private string activeSceneName;

    [Header("Fade Canvas prefab")]
    public GameObject fadeCanvasPrefab;

    private GameObject fadeCanvasInstance;
    private Image fadeImage;
    private AudioSource audioSource;

    private TutorialButton tutorialButton;
    private ModeButton modeButton;

   private void Start()
    {
        audioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
        activeSceneName = SceneManager.GetActiveScene().name;
        tutorialButton = FindObjectOfType<TutorialButton>();
        modeButton = FindObjectOfType<ModeButton>();
        EnsureFadeCanvas();
        FadeInOnSceneLoad();
    }

    private void EnsureFadeCanvas()
    {
        if (fadeCanvasInstance == null)
        {
            fadeCanvasInstance = Instantiate(fadeCanvasPrefab);
            fadeCanvasInstance.name = "FadeCanvas_Instance";

            fadeImage = fadeCanvasInstance.GetComponentInChildren<Image>();
            if (fadeImage == null)
                Debug.LogError("FadeCanvas prefab must have an Image component as a child object.");

            fadeImage.gameObject.SetActive(false);
        } 
    }

    private void FadeInOnSceneLoad()
    {
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            fadeImage.DOKill();

            Color color = fadeImage.color;
            color.a = 1f;
            fadeImage.color = color;

            fadeImage.DOFade(0f, 1f)
                .SetEase(Ease.OutQuart)
                .OnComplete(() =>
                {
                    fadeImage.gameObject.SetActive(false);
                });

            if (audioSource != null)
            {
                audioSource.DOKill();
                audioSource.DOFade(1f, 1f);
            }
        }
    }
    public void To_Load()
    {
        MoveScene(NextLogicalScene);
    }

    public void OnlyMoveScene()
    {
        string sceneToLoad = GetSceneNameForLogicalScene(NextLogicalScene);
        SceneManager.LoadScene(sceneToLoad);
    }

    public void MoveScene(LogicalScene logicalScene)
    {
        if (activeSceneName == "1_Start_TGS" && GameMan.Instance.SkipToGame)
        {
            logicalScene = LogicalScene.Game;
        }

        if (activeSceneName == "MidYearReport" && !GameManager.ClearFlag)
        {
            logicalScene = LogicalScene.Start;
        }
        else if (activeSceneName == "MidYearReport" && GameManager.ClearFlag)
        {
            logicalScene = LogicalScene.Game;
        }

        string sceneToLoad = GetSceneNameForLogicalScene(logicalScene);

        if (sceneToLoad == "10a_ClearBoss" || sceneToLoad == "10b_FailBoss")
        {
            GameMan.Instance.GaugeRate = 0f;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    public void DoTweenMoveScene()
    {
        LogicalScene logicalScene = NextLogicalScene;
        if (activeSceneName == "1_Start_TGS" && GameMan.Instance.SkipToGame)
        {
            logicalScene = LogicalScene.Game;
        }

        if (activeSceneName == "MidYearReport" && !GameManager.ClearFlag)
        {
            logicalScene = LogicalScene.Start;
        }
        else if (activeSceneName == "MidYearReport" && GameManager.ClearFlag)
        {
            logicalScene = LogicalScene.Game;
        }

        string sceneToLoad = GetSceneNameForLogicalScene(logicalScene);

        if (sceneToLoad == "10a_ClearBoss" || sceneToLoad == "10b_FailBoss")
        {
            GameMan.Instance.GaugeRate = 0f;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    private string GetSceneNameForLogicalScene(LogicalScene logicalScene)
    {
        var map = SceneDatabase.SceneMap[logicalScene];
        bool tutorial = GameMan.Instance.Tutorial;
        bool hard = GameMan.Instance.Hard;
        string currentScene = SceneManager.GetActiveScene().name;

        if (logicalScene == LogicalScene.Analyse)
        {
            if (currentScene == "5_TutorialLearningMechanic")
            {
                if (hard && !string.IsNullOrEmpty(map.hard))
                    return map.hard;
                return map.easy;
            }

            if (tutorial && !string.IsNullOrEmpty(map.tutorial))
                return map.tutorial;

            if (hard && !string.IsNullOrEmpty(map.hard))
                return map.hard;
            return map.easy;
        }

        if (logicalScene == LogicalScene.Game)
        {
            if (currentScene == "7_Tutorial_Game_TokyoGameShow")
            {
                if (hard && !string.IsNullOrEmpty(map.hard))
                    return map.hard;
                return map.easy;
            }

            if (tutorial && !string.IsNullOrEmpty(map.tutorial))
                return map.tutorial;

            if (hard && !string.IsNullOrEmpty(map.hard))
                return map.hard;
            return map.easy;
        }

        if (logicalScene == LogicalScene.ResultBoss)
        {
            float gaugeRate = GameMan.Instance.GaugeRate;
            if (gaugeRate <= 0.01f)
            {
                return "10b_FailBoss";
            }
            else if (gaugeRate >= 0.4f)
            {
                return "10a_ClearBoss";
            }
            return map.easy;
        }

        if (!string.IsNullOrEmpty(map.easy))
            return map.easy;
        if (!string.IsNullOrEmpty(map.tutorial))
            return map.tutorial;
        if (!string.IsNullOrEmpty(map.hard))
            return map.hard;

        Debug.LogError("Scene mapping not found for logical scene: " + logicalScene);
        return "";
    }

    public IEnumerator ShowGameObject(GameObject target, float sec)
    {
        target.SetActive(true);
        yield return new WaitForSeconds(sec);
        target.SetActive(false);
    }

   public void FadeScene()
    {
        EnsureFadeCanvas();
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;

            audioSource?.DOFade(0f, 1f);

            fadeImage.DOFade(1f, 1f)
                .SetEase(Ease.OutQuart)
                .OnComplete(DoTweenMoveScene);
        }
        else
        {
            Debug.LogError("fadeImage is null in FadeScene()");
            DoTweenMoveScene();
        }
    }

    public void FadeIn()
    {
        EnsureFadeCanvas();
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            fadeImage.DOKill();
            audioSource?.DOKill();

            Color color = fadeImage.color;
            color.a = 1f;
            fadeImage.color = color;

            audioSource?.DOFade(1f, 1f);

            fadeImage.DOFade(0f, 1f)
                .SetEase(Ease.OutQuart)
                .OnComplete(() =>
                {
                    fadeImage.gameObject.SetActive(false);
                    DoTweenMoveScene();
                });
        }
        else
        {
            Debug.LogError("fadeImage is null in FadeIn()");
            DoTweenMoveScene();
        }
    }

}
