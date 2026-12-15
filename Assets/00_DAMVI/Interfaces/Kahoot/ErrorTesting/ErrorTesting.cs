
using System.Collections.Generic;
using UnityEngine;

public class ErrorTesting : MonoBehaviour
{
    private const string TestKahootId = "TestKahoot";

    // -------------------------
    // Validation Tests
    // -------------------------

    [ContextMenu("Error Tests/Validation/Null Entries")]
    public void TestNullEntries()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();
        leaderboard.entries = null;

        SaveTestLeaderboard(leaderboard, "Null Entries");
    }

    [ContextMenu("Error Tests/Validation/Null Entry")]
    public void TestNullEntry()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();

        leaderboard.entries = new List<LeaderboardEntryDTO>
        {
            null
        };

        SaveTestLeaderboard(leaderboard, "Null Entry");
    }

    [ContextMenu("Error Tests/Validation/Empty Player Name")]
    public void TestEmptyPlayerName()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();

        leaderboard.entries = new List<LeaderboardEntryDTO>
        {
            CreateEntry("", 100, 30f)
        };

        SaveTestLeaderboard(leaderboard, "Empty Player Name");
    }

    [ContextMenu("Error Tests/Validation/Negative Score")]
    public void TestNegativeScore()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();

        leaderboard.entries = new List<LeaderboardEntryDTO>
        {
            CreateEntry("Player", -10, 30f)
        };

        SaveTestLeaderboard(leaderboard, "Negative Score");
    }

    [ContextMenu("Error Tests/Validation/Invalid Completion Time")]
    public void TestInvalidCompletionTime()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();

        leaderboard.entries = new List<LeaderboardEntryDTO>
        {
            CreateEntry("Player", 100, float.NaN)
        };

        SaveTestLeaderboard(leaderboard, "Invalid Completion Time");
    }

    [ContextMenu("Error Tests/Validation/Run All")]
    public void TestAllValidation()
    {
        TestNullEntries();
        TestNullEntry();
        TestEmptyPlayerName();
        TestNegativeScore();
        TestInvalidCompletionTime();
    }

    // -------------------------
    // Read Tests
    // -------------------------

    [ContextMenu("Error Tests/Read/Invalid Kahoot ID")]
    public void TestInvalidKahootId()
    {
        KahootPersistance.Instance.XML.LoadLeaderboard("../Invalid/ID");

        Debug.Log("[ErrorTesting] Invalid Kahoot ID test executed.");
    }

    [ContextMenu("Error Tests/Read/Nonexistent Leaderboard")]
    public void TestNonexistentLeaderboard()
    {
        KahootPersistance.Instance.XML.LoadLeaderboard("KahootInexistente");

        Debug.Log("[ErrorTesting] Nonexistent leaderboard test executed.");
    }

    // -------------------------
    // Write Tests
    // -------------------------

    [ContextMenu("Error Tests/Write/Invalid Kahoot ID")]
    public void TestInvalidWriteId()
    {
        LeaderboardDTO leaderboard = CreateValidLeaderboard();

        leaderboard.kahootId = "../Invalid/Path";

        SaveTestLeaderboard(leaderboard, "Invalid Write ID");
    }

    // -------------------------
    // Helpers
    // -------------------------

    private LeaderboardDTO CreateValidLeaderboard()
    {
        return new LeaderboardDTO
        {
            kahootId = TestKahootId,
            kahootTitle = "Test Kahoot",
            entries = new List<LeaderboardEntryDTO>()
        };
    }

    private LeaderboardEntryDTO CreateEntry(
        string playerName,
        int score,
        float completionTime)
    {
        return new LeaderboardEntryDTO
        {
            playerName = playerName,
            score = score,
            completionTime = completionTime
        };
    }

    private void SaveTestLeaderboard(
    LeaderboardDTO leaderboard,
    string testName)
    {
        Debug.Log($"[ErrorTesting] Starting test: {testName}");

        bool result = KahootPersistance.Instance.XML.SaveLeaderboard(leaderboard);

        if (!result)
        {
            Debug.Log($"[ErrorTesting] Validation rejected: {testName}");
        }
        else
        {
            Debug.LogWarning($"[ErrorTesting] Test unexpectedly succeeded: {testName}");
        }
    }
}
