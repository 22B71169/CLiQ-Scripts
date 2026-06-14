using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningScene : MonoBehaviour
{
    public SceneChanger sceneChanger;
    public float delay = 2.0f;

    //wait for a couple of seconds before moving to the next scene
    private void Start()
    {
        SoundManager.Instance.PauseBGM();
        StartCoroutine(WaitAndChangeScene(delay));
    }
    private IEnumerator WaitAndChangeScene(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        sceneChanger.FadeScene();
    }
}
