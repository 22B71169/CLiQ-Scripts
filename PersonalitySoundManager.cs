using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersonalitySoundManager : MonoBehaviour
{
    //public Keyboard_Personality personality;

    private Dictionary<string, string> localizedToEnglish = new Dictionary<string, string>()
    {
        // Extraversion
        { "外向性", "Extraversion" },
        { "외향성", "Extraversion" },
        { "Extraversion", "Extraversion" },
        { "Extraversie", "Extraversion" },
        { "Extravertiertheit", "Extraversion" },

        // Agreeableness
        { "協調性", "Agreeableness" },
        { "동의 가능성", "Agreeableness" },
        { "合群性", "Agreeableness" },
        { "Agreeableness", "Agreeableness" },
        { "Overeenstemming", "Agreeableness" },
        { "Agréabilité", "Agreeableness" },
        { "Annehmlichkeit", "Agreeableness" },

        // Emotional Stability
        { "情緒的安定性", "Emotional Stability" },
        { "정서적 안정", "Emotional Stability" },
        { "情绪稳定", "Emotional Stability" },
        { "Emotional Stability", "Emotional Stability" },
        { "Emotionele Stabiliteit", "Emotional Stability" },
        { "Stabilité Émotionnelle", "Emotional Stability" },
        { "Emotionale Stabilität", "Emotional Stability" },

        // Conscientiousness
        { "誠実性", "Conscientiousness" },
        { "성실성", "Conscientiousness" },
        { "自觉性", "Conscientiousness" },
        { "Conscientiousness", "Conscientiousness" },
        { "Gewetenloosheid", "Conscientiousness" },
        { "Conscience professionnelle", "Conscientiousness" },
        { "Gewissenhaftigkeit", "Conscientiousness" },

        // Openness to Experience
        { "開放性", "Openness" },
        { "경험에 대한 개방성", "Openness" },
        { "开放体验", "Openness" },
        { "Openness to Experience", "Openness" },
        { "Openheid voor ervaring", "Openness" },
        { "Ouverture à l'expérience", "Openness" },
        { "Offenheit für Erfahrungen", "Openness" },
    };

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

     private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
       if (scene.name == "3_PersonalityQuiz")
        {
            SoundManager.Instance.PauseBGM();
            SoundManager.Instance.PlayBGM(BGMSoundData.BGM.Personality);
        }
    }


    void Update()
    {

        if (Keyboard_Personality.Instance == null) return;

        string localizedTrait = Keyboard_Personality.Instance.HighestTrait;

        if (string.IsNullOrEmpty(localizedTrait)) return;

        if (localizedToEnglish.TryGetValue(localizedTrait, out string englishTrait))
        {
            // Debug.Log("Top Trait in English is: " + englishTrait);
        }
        else
        {
            // Debug.LogWarning($"Trait '{localizedTrait}' not found in localization dictionary. Returning original.");
            // Debug.Log("Top Trait: " + localizedTrait);
        }
    }

    /// <param name="isCorrect">True for correct, false for false sound.</param>
    /// <param name="index">1-based index (1, 2, or 3 for correct; 1 or 2 for false).</param>
    public void PlayPersonalitySE(bool isCorrect, int index)
    {
        if (Keyboard_Personality.Instance == null) return;

        string localizedTrait = Keyboard_Personality.Instance.HighestTrait;
        if (string.IsNullOrEmpty(localizedTrait))
        {
            Debug.LogWarning("HighestTrait is null or empty.");
            return;
        }

        if (!localizedToEnglish.TryGetValue(localizedTrait, out string englishTrait))
        {
            englishTrait = localizedTrait; // fallback
        }

        SESoundData.SE seToPlay;

        switch (englishTrait)
        {
            case "Extraversion":
                seToPlay = GetSEEnum("Extraversion", isCorrect, index);
                break;
            case "Agreeableness":
                seToPlay = GetSEEnum("Agreeableness", isCorrect, index);
                break;
            case "Conscientiousness":
                seToPlay = GetSEEnum("Conscientiousness", isCorrect, index);
                break;
            case "Emotional Stability":
                seToPlay = GetSEEnum("EmotionalStability", isCorrect, index);
                break;
            case "Openness":
                seToPlay = GetSEEnum("OpennessToExperience", isCorrect, index);
                break;
            default:
                Debug.LogWarning($"Trait '{englishTrait}' not mapped to SE enum.");
                return;
        }

        Debug.Log("SE to play: " + seToPlay.ToString());
        SoundManager.Instance.PlaySE(seToPlay);
    }

    // Helper to get the enum value by name pattern
    private SESoundData.SE GetSEEnum(string trait, bool isCorrect, int index)
    {
        string suffix = isCorrect ? $"Correct{index}" : $"False{index}";
        string enumName = $"{trait}_{suffix}";
        if (System.Enum.TryParse(enumName, out SESoundData.SE result))
        {
            return result;
        }
        Debug.LogWarning($"SE enum '{enumName}' not found.");
        return SESoundData.SE.NHK_False1; // fallback
    }
    
    public int GetSubtitleRowIndex(bool isCorrect, int index) //subtitles 
    {
        if (Keyboard_Personality.Instance == null) return -1;

        string localizedTrait = Keyboard_Personality.Instance.HighestTrait;
        if (string.IsNullOrEmpty(localizedTrait)) return -1;

        if (!localizedToEnglish.TryGetValue(localizedTrait, out string englishTrait))
        {
            englishTrait = localizedTrait; // fallback
        }

        Dictionary<string, Dictionary<string, int>> subtitleMap = new Dictionary<string, Dictionary<string, int>>()
        {
            { "Extraversion", new Dictionary<string, int>//Kat
                {
                    { "Correct1", 74 },//iizo
                    { "Correct2", 75 },//sugoii ne
                    { "Correct3", 74 },//iizo
                    { "False1", 76 },//oo achaa
                    { "False2", 77 }//tonda
                }
            },
            { "Agreeableness", new Dictionary<string, int>//Haru
                {
                    { "Correct1", 78 },//sasuga
                    { "Correct2", 79 },//umai
                    { "Correct3", 79 },//umai
                    { "False1", 80 },//arara
                    { "False2", 81 }//otto
                }
            },
            { "Conscientiousness", new Dictionary<string, int> //Furuichi
                {
                    { "Correct1", 53 },//eeyan
                    { "Correct2", 53 },//eeyan
                    { "Correct3", 53 },//eeyan
                    { "False1", 54 },//soraakan
                    { "False2", 54 }//soraakan
                }
            },
            { "Emotional Stability", new Dictionary<string, int> //Sugisaki
                {
                    { "Correct1", 49 },//ii nee
                    { "Correct2", 51 },//tensai kai yo
                    { "Correct3", 51 },//tensai kai yo
                    { "False1", 52 },//ja sotchi kai
                    { "False2", 50 } //dame dame
                }
            },
            { "Openness", new Dictionary<string, int> //Hata
                {
                    { "Correct1", 55 },//saikou
                    { "Correct2", 57 },//nice
                    { "Correct3", 57 },//nice
                    { "False1", 56 },//saitei
                    { "False2", 58 }//zan'nen
                }
            }
        };

        string key = (isCorrect ? "Correct" : "False") + index;

        if (subtitleMap.ContainsKey(englishTrait) && subtitleMap[englishTrait].ContainsKey(key))
        {
            return subtitleMap[englishTrait][key];
        }

        Debug.LogWarning($"No subtitle found for {englishTrait} - {key}");
        return -1; // default or error case
    }
}
