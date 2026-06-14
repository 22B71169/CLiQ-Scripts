using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestionData", menuName = "Questionnaire/Question Data")]
public class QuestionData : ScriptableObject
{
    [Header("List of questions")]
    public List<questions> questions = new List<questions>();
}

[System.Serializable]
public class questions
{
    [Header("Filter identifier")]
    public string identifier;
    [Header("String field name")]
    [TextArea]
    public string question;
}


