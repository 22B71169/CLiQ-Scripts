using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResultSceneManager : MonoBehaviour
{
    ResultAnim resultAnim;
    public string nextscene;
    private SceneChanger sceneChanger;

    private void Start()
    {
        sceneChanger = FindObjectOfType<SceneChanger>();
    }

    private void Update()
    {
        if (resultAnim.GaugeRate >= 1.0f || resultAnim.GaugeRate <= 0.6f || resultAnim.GaugeRate <= 0.4f)
        {
            nextscene = "ClearBoss";
        }
        else if (resultAnim.GaugeRate <= 0.01f)
        {
            nextscene = "FailBoss";
        }

        //sceneChanger.NextSceneName = nextscene;
    }
    
    

}
