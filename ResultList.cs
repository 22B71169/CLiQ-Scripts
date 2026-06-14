using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class ResultList : MonoBehaviour
{
    [SerializeField] private GameObject tweetPrefab;
    [SerializeField] private Transform contentRoot;
    private GameMan gameMan;

    public int initial_length;
    private void Start()
    {
        initial_length = NHK_Tweet.resultData.Count;
        if (gameMan == null)
            gameMan = FindObjectOfType<GameMan>();
        // if (NHK_Tweet.resultData.Count > 0)
        // {
        //     if (NHK_Tweet.resultData.Count > 1)
        //         NHK_Tweet.resultData.RemoveAt(NHK_Tweet.resultData.Count - 1);

        //     if (NHK_Tweet.iconNumList.Count > 0)
        //     {
        //         // remove last item if there's more than one
        //         if (NHK_Tweet.iconNumList.Count > 1)
        //             NHK_Tweet.iconNumList.RemoveAt(NHK_Tweet.iconNumList.Count - 1);
        //     }
        //}

        // Avoid index out of range 
        //int resultCount = Mathf.Min(NHK_Tweet.resultData.Count - 3, NHK_Tweet.iconNumList.Count); 

        for (int i = 0; i < initial_length; i += 3)
        {
            // makes sure that it doesn't go out of bounds due the new division of languages
            if (i / 3 < NHK_Tweet.iconNumList.Count && i / 3 < NHK_Tweet.RW_boolList.Count)
            {
                R_Tweet r_Tweet = Instantiate(tweetPrefab, contentRoot).GetComponent<R_Tweet>();

                r_Tweet.Icon_Initialize(NHK_Tweet.iconNumList[i / 3]);
                r_Tweet.TweetBG_Initialize(NHK_Tweet.RW_boolList[i / 3]);

                StartCoroutine(r_Tweet.List_Initialize(i));
            }
            else
            {
                //Debug.LogWarning("Insufficient icon or RW_boolList data for index: " + i / 3); doesnt work correctly 
            }
        }
    }
}