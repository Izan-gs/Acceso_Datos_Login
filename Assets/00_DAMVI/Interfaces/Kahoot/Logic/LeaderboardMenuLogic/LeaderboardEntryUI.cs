using UnityEngine;
using TMPro;
using System;

public class LeaderboardEntryUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text positionText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;

    public void Initialize(int position, LeaderboardEntryDTO entry)
    {
        positionText.text = position.ToString();
        nameText.text = entry.playerName;
        scoreText.text = entry.score.ToString();
        timeText.text = FormatTime(entry.completionTime);
    }

    private string FormatTime(float seconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(seconds);

        string formattedTime;

        if (time.TotalHours >= 1)
        {
            formattedTime = time.ToString(@"hh\:mm\:ss");
        }
        else
        {
            formattedTime = time.ToString(@"mm\:ss");
        }

        return formattedTime;
    }
}

//1.En leaderboards, no aparece el texto del xml, pone el nombre y .JSON, no sé si estmaos mirando uno que no toca o necesitas que te pase los scripts para recordar las funcones que hemos usado.
//2. Debemos hacer lo mismo de la notificación para que actualice en el report no?, con el check de if kahootevents != null, desuscripción)
//3. Sigue sin ir lo del text de reports, encima ahora ni siqueira se ve.