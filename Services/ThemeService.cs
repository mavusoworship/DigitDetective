public static class ThemeService
{
    public static readonly string[] Themes = { "aurora", "ocean", "sunset", "forest", "midnight", "rose" };

    public static void Apply(string theme)
    {
        var dict = Application.Current!.Resources;
        switch (theme.ToLower())
        {
            case "ocean":
                Set(dict, "Bg1", "Ocean_Bg1"); Set(dict, "Bg2", "Ocean_Bg2"); Set(dict, "Bg3", "Ocean_Bg3");
                Set(dict, "Accent", "Ocean_Accent"); Set(dict, "Accent2", "Ocean_Accent2");
                break;
            case "sunset":
                Set(dict, "Bg1", "Sunset_Bg1"); Set(dict, "Bg2", "Sunset_Bg2"); Set(dict, "Bg3", "Sunset_Bg3");
                Set(dict, "Accent", "Sunset_Accent"); Set(dict, "Accent2", "Sunset_Accent2");
                break;
            case "forest":
                Set(dict, "Bg1", "Forest_Bg1"); Set(dict, "Bg2", "Forest_Bg2"); Set(dict, "Bg3", "Forest_Bg3");
                Set(dict, "Accent", "Forest_Accent"); Set(dict, "Accent2", "Forest_Accent2");
                break;
            case "midnight":
                Set(dict, "Bg1", "Midnight_Bg1"); Set(dict, "Bg2", "Midnight_Bg2"); Set(dict, "Bg3", "Midnight_Bg3");
                Set(dict, "Accent", "Midnight_Accent"); Set(dict, "Accent2", "Midnight_Accent2");
                break;
            case "rose":
                Set(dict, "Bg1", "Rose_Bg1"); Set(dict, "Bg2", "Rose_Bg2"); Set(dict, "Bg3", "Rose_Bg3");
                Set(dict, "Accent", "Rose_Accent"); Set(dict, "Accent2", "Rose_Accent2");
                break;
            default: // aurora
                dict["Bg1"] = Color.FromArgb("#0C0B14");
                dict["Bg2"] = Color.FromArgb("#12111C");
                dict["Bg3"] = Color.FromArgb("#1A1830");
                dict["Accent"] = Color.FromArgb("#6D5EFC");
                dict["Accent2"] = Color.FromArgb("#2DD4BF");
                break;
        }
    }

    static void Set(ResourceDictionary d, string target, string source)
        => d[target] = d[source];
}