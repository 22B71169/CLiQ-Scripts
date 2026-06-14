using UnityEngine;

public class StarRatingManager : MonoBehaviour
{
    public StarRating easyStarsDrag;
    public StarRating hardStarsDrag;

    public int EasyStarsRating => easyStarsDrag.CurrentRating;
    public int HardStarsRating => hardStarsDrag.CurrentRating;

    private GameMan gameManager;

    void Start()
    {
        gameManager = GameMan.Instance;
        UpdateStarsBasedOnDifficulty();
    }

    void Update()
    {
        UpdateStarsBasedOnDifficulty();
        GetCurrentRating();
        gameManager.EasyStars = EasyStarsRating;
        gameManager.HardStars = HardStarsRating;
    }

    public void UpdateStarsBasedOnDifficulty()
    {
        if (GameMan.Instance.Hard)
        {
            easyStarsDrag.ResetRating();
            hardStarsDrag.gameObject.SetActive(true);
        }
        else
        {
            hardStarsDrag.ResetRating();
            easyStarsDrag.gameObject.SetActive(true);
        }
    }

    public int GetCurrentRating()
    {
        //Debug.Log("Easy Stars: " + EasyStarsRating + ", Hard Stars: " + HardStarsRating);
        return GameMan.Instance.Hard ? HardStarsRating : EasyStarsRating;
    }
}
