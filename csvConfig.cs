using System.Collections.Generic;

public static class csvConfig
{
    private static readonly Dictionary<string, string> csvDelimiters = new Dictionary<string, string>
    {
        { "TutorialData", "|" },
        { "LocalizationData", "," },
        { "Newspaper", "|"},
        { "Personas","|"},
        { "Tickets", ","},
        { "Default", "," },
        { "Explanation", "|"},
        { "Credits", "|"},
        { "Introduction", "|"},
        { "GameNHK" , "|"},
        { "NewsTakeru" , ","},
        { "NewsTakeru_NewLanguageSystem" , "|"},
        { "YearReport", "|"},
        { "MidYearReport", "|"},
        { "HelpMenu", "|"},
        { "TIPI", "|"},
        { "1a_Warning", "|"},
        { "2_TGSIntroduction", "|"},
        { "4_AfterPersonality", "|"},
        { "5_TGS_AnalyseTutorial","|"},
        { "6_Tickets" , ","},
        { "7_GameTutorial" , "|"},
        { "6_Newspaper", "|"},
        { "6_CLIQPersona","|"},
        { "6b_Newspaper", "|" },
        { "6b_SmartCityPersona", "|"},
        { "6b_Tickets", "|" },
        { "8_GameCLIQ", "|"},
        { "8_Game2CLIQ", "|"},
        { "8_Mika&LunaTweets", "|"},
        { "8_Headlines", "|" },
        { "8_SmartCity", "|" },
        { "10_Boss" , "|"}

    };

    /// <summary>
    /// Gets the delimiter for a given CSV file name.
    /// </summary>
    /// <param name="csvFileName">The name of the CSV file.</param>
    /// <returns>The delimiter for the CSV file.</returns>
    public static string GetDelimiter(string csvFileName)
    {
        if (csvDelimiters.TryGetValue(csvFileName, out string delimiter))
        {
            return delimiter;
        }

        return csvDelimiters["Default"];
    }
}