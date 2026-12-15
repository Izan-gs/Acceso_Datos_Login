using System;
using System.Collections.Generic;

[Serializable]
public class LeaderboardDTO
{
    public string kahootId;
    public string kahootTitle;
    public List<LeaderboardEntryDTO> entries;
}

[Serializable]
public class LeaderboardInfoDTO
{
    public string kahootId;
    public string kahootTitle;
}

[Serializable]
public class LeaderboardEntryDTO
{
    public string playerName;
    public int score;
    public float completionTime;
}