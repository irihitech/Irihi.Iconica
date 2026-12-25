using System;
using System.Diagnostics;
using System.IO;

namespace Irihi.Iconica.Demo.Localization;

internal static class LanguagePreferences
{
    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Iconica", "language.txt");

    public static void InitializeDesktop()
    {
        string? preference = null;
        try
        {
            if (File.Exists(FilePath)) preference = File.ReadAllText(FilePath).Trim();
        }
        catch (IOException ex) { Debug.WriteLine(ex); }
        catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); }

        Languages.SavePreference = SaveDesktop;
        Languages.Initialize(preference);
    }

    private static void SaveDesktop(string language)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, language);
        }
        catch (IOException ex) { Debug.WriteLine(ex); }
        catch (UnauthorizedAccessException ex) { Debug.WriteLine(ex); }
    }
}
