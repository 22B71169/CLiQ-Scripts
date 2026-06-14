using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum LogicalScene
{
    Start,
    Warning,
    Introduction,
    PersonalityQuiz,
    AfterPersonality,
    Game,        // Logical step after AfterPersonality
    Result,
    ResultBoss,  // now Analyse should come after this
    Analyse,     // Logical step after ResultBoss
    Credits
}

public class SceneDatabase : MonoBehaviour
{
    public static SceneDatabase Instance { get; private set; }
    void Start()
    {
        //dont destroy on load
        DontDestroyOnLoad(gameObject);
    }

        private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Debug.LogWarning("Multiple instances of SceneDatabases are detected.");
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    // <summary>
    // Maps logical scenes to their corresponding scene names.
    // The tuple contains three strings: tutorial, easy, and hard.
    // The tutorial scene is optional and can be null.
    // The easy and hard scenes are required for the Game logical scene.
    // </summary>
    public static Dictionary<LogicalScene, (string tutorial, string easy, string hard)> SceneMap =
    new Dictionary<LogicalScene, (string, string, string)>
    {
        { LogicalScene.Start, (null, "1_Start_TGS", null) },
        { LogicalScene.Warning, (null, "1a_Warning", null) },
        { LogicalScene.Introduction, (null, "2_TGS_Introduction", null) },
        { LogicalScene.PersonalityQuiz, (null, "3_PersonalityQuiz", null) },
        { LogicalScene.AfterPersonality, (null, "4_AfterPersonality", null) },
        { LogicalScene.Game, ("7_Tutorial_Game_TokyoGameShow", "8_Game_TokyoGameShow_Easy", "8_Game_TokyoGameShow_Hard") },
        { LogicalScene.Result, (null, "9_Result", null) },
        { LogicalScene.ResultBoss, ("10a_ClearBoss", "10b_FailBoss", null) },
        { LogicalScene.Analyse, ("5_TutorialLearningMechanic", "6_AnalyseNews", "6b_AnalyseNews_Hard") },
        { LogicalScene.Credits, (null, "11_Credits", null) }
    };
}
