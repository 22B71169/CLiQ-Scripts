using System.Collections;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    public GameObject warningPanel;
    public GameObject noUserWarningPanel;
    public SceneChanger sceneChanger;

    private Coroutine warningCoroutine;
    private Coroutine noUserWarningCoroutine;

    public void OnStartButtonPressed()
    {
        if (string.IsNullOrEmpty(GameMan.Instance.PlayerName))
        {
            if (noUserWarningCoroutine != null)
                StopCoroutine(noUserWarningCoroutine);

            noUserWarningCoroutine = StartCoroutine(ShowNoUserWarning());
            return;
        }

        bool isHard = GameMan.Instance.Hard;
        int selectedStars = isHard ? GameMan.Instance.HardStars : GameMan.Instance.EasyStars;

        if (selectedStars < 1)
        {
            if (warningCoroutine != null)
                StopCoroutine(warningCoroutine);

            warningCoroutine = StartCoroutine(ShowWarning());
        }
        else
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.Start);
            sceneChanger.FadeScene();
        }
    }

    private IEnumerator ShowWarning()
    {
        if (warningPanel != null)
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.False);
            warningPanel.SetActive(true);
            yield return new WaitForSeconds(3f);
            warningPanel.SetActive(false);
            warningCoroutine = null;
        }
    }

    private IEnumerator ShowNoUserWarning()
    {
        if (noUserWarningPanel != null)
        {
            SoundManager.Instance.PlaySE(SESoundData.SE.False);
            noUserWarningPanel.SetActive(true);
            yield return new WaitForSeconds(3f);
            noUserWarningPanel.SetActive(false);
            noUserWarningCoroutine = null;
        }
    }

    // 🔻 Call this from the Close button on the warning panel
    public void OnCloseWarningPressed()
    {
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
            warningCoroutine = null;
        }

        warningPanel.SetActive(false);
    }

    // 🔻 Call this from the Close button on the no-user-warning panel
    public void OnCloseNoUserWarningPressed()
    {
        if (noUserWarningCoroutine != null)
        {
            StopCoroutine(noUserWarningCoroutine);
            noUserWarningCoroutine = null;
        }

        noUserWarningPanel.SetActive(false);
    }
}
