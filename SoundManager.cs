using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics; 
using Debug = UnityEngine.Debug; 

public class SoundManager : MonoBehaviour
{
    [SerializeField] AudioSource bgmAudioSource;
    [SerializeField] AudioSource seAudioSource;

    [SerializeField] List<BGMSoundData> bgmSoundDatas;
    [SerializeField] List<SESoundData> seSoundDatas;

    public float masterVolume = 1;
    public float bgmMasterVolume = 1;
    public float seMasterVolume = 1;

    public static int gameloop = 0;

    public static SoundManager Instance { get; private set; }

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

    public void PlayBGM(BGMSoundData.BGM bgm)
    {
        BGMSoundData data = bgmSoundDatas.Find(d => d.bgm == bgm);
        if (data == null)
        {
            Debug.LogWarning($"[SoundManager] Tried to play BGM '{bgm}', but no data found.");
            return;
        }

        bgmAudioSource.clip = data.audioClip;
        bgmAudioSource.volume = data.volume * bgmMasterVolume * masterVolume;
        bgmAudioSource.loop = data.Loop;
        bgmAudioSource.Play();

        LogCaller("BGM", bgm.ToString());
    }

    public void PlaySE(SESoundData.SE se)
    {
        SESoundData data = seSoundDatas.Find(d => d.se == se);
        if (data == null)
        {
            Debug.LogWarning($"[SoundManager] Tried to play SE '{se}', but no data found.");
            return;
        }

        seAudioSource.volume = data.volume * seMasterVolume * masterVolume;
        seAudioSource.PlayOneShot(data.audioClip);

        LogCaller("SE", se.ToString());
    }

    public void PauseBGM()
    {
        bgmAudioSource.Pause();
    }

    /// <param name="soundType">"BGM" or "SE"</param>
    /// <param name="soundName">The name of the sound</param>
    private void LogCaller(string soundType, string soundName)
    {
        StackTrace stackTrace = new StackTrace();
        var caller = stackTrace.GetFrame(2)?.GetMethod(); 

        string callerClass = caller?.DeclaringType != null ? caller.DeclaringType.Name : "UnknownClass";
        string callerMethod = caller?.Name ?? "UnknownMethod";

        Debug.Log($"[SoundManager] {soundType} '{soundName}' is played. Called by {callerClass}.{callerMethod}");
    }
}

[System.Serializable]
public class BGMSoundData
{
    public enum BGM
    {
        Title,
        Story,
        Play,
        Ending,
        GameClear,
        GameOver,
        BreakingNews,
        Result,
        Personality
    }

    public BGM bgm;
    public AudioClip audioClip;
    [Range(0, 1)]
    public float volume = 1;
    public bool Loop;
}

[System.Serializable]
public class SESoundData
{
    public enum SE
    {
        Click,
        Start,
        CantStart,
        Correct,
        False,
        Ring,
        GameStart,

        // NHK related sounds
        NHK_Correct1,
        NHK_Correct2,
        NHK_Correct3,
        NHK_False1,
        NHK_False2,
        NHK_False3,

        // new mechanic sounds
        PickupSound,

        // personality mechanics
        Extraversion_Correct1,
        Extraversion_Correct2,
        Extraversion_Correct3,
        Extraversion_False1,
        Extraversion_False2,

        Agreeableness_Correct1,
        Agreeableness_Correct2,
        Agreeableness_Correct3,
        Agreeableness_False1,
        Agreeableness_False2,

        Conscientiousness_Correct1,
        Conscientiousness_Correct2,
        Conscientiousness_Correct3,
        Conscientiousness_False1,
        Conscientiousness_False2,

        EmotionalStability_Correct1,
        EmotionalStability_Correct2,
        EmotionalStability_Correct3,
        EmotionalStability_False1,
        EmotionalStability_False2,

        OpennessToExperience_Correct1,
        OpennessToExperience_Correct2,
        OpennessToExperience_Correct3,
        OpennessToExperience_False1,
        OpennessToExperience_False2
    }

    public SE se;
    public AudioClip audioClip;
    [Range(0, 1)]
    public float volume = 1;
}
