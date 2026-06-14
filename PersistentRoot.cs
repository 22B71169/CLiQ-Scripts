using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentRoot : MonoBehaviour
{
    public static PersistentRoot Instance;

    [Header("Assign in Inspector")]
    public Transform radarChartContainer; // empty GameObject in bootstrap scene

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReturnRadarChartToPersistent()
    {
        if (RadarChartCopyController.Instance != null)
        {
            RadarChartCopyController.Instance.ReturnToPersistent(PersistentRoot.Instance.radarChartContainer);
        }
    }
}