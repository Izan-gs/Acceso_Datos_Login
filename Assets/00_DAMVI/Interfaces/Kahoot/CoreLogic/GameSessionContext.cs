public static class GameSessionContext
{
    public static string Username { get; private set; }

    public static KahootEntry SelectedKahoot { get; private set; }

    public static KahootDTO Kahoot { get; private set; }

    public static string KahootId { get; private set; }

    public static bool HasActiveSession =>
        SelectedKahoot != null &&
        Kahoot != null &&
        !string.IsNullOrWhiteSpace(Username);

    public static void StartSession(string username, KahootEntry kahootEntry)
    {
        Username = username;
        SelectedKahoot = kahootEntry;
        Kahoot = kahootEntry.Kahoot;
        KahootId = kahootEntry.KahootId;
    }

    public static void ClearSession()
    {
        Username = string.Empty;
        SelectedKahoot = null;
        Kahoot = null;
        KahootId = string.Empty;
    }
}
