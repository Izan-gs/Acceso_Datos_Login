/// <summary>
/// Stores the currently authenticated user session.
/// The data persists between scene changes.
/// </summary>
public static class UserSession
{
    public static bool HasActiveSession { get; private set; }

    public static int UserId { get; private set; }

    public static string Username { get; private set; }

    public static void StartSession(int userId, string username)
    {
        UserId = userId;
        Username = username;

        HasActiveSession = true;
    }

    public static void EndSession()
    {
        UserId = -1;
        Username = string.Empty;

        HasActiveSession = false;
    }
}
