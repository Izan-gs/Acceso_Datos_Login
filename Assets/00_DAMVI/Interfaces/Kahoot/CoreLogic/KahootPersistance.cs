using System.Collections.Generic;
using UnityEngine;

public class KahootPersistance : Singleton<KahootPersistance>
{
    // JSON - Kahoot Question System
    private PersistenceJSON PJSON;
    // XML - Leaderboard System
    private PersistenceXML PXML;
    // TXT - Report System
    private PersistenceTXT PTXT;

    public PersistenceJSON JSON => PJSON;
    public PersistenceXML XML => PXML;
    public PersistenceTXT TXT => PTXT;




    protected override void Awake()
    {
        base.Awake();


        InitializePersistence();
    }




    // Persistence systems initialization
    private void InitializePersistence()
    {
        IPathsManager pathsManager = new PathsManagerNonStatic(); // Se crea el paths manager para que los sistemas de persistencia lo usen

        PJSON = new PersistenceJSON(pathsManager, Application.persistentDataPath); // Se envía el pathManager y la ruta de guardado

        PXML = new PersistenceXML(pathsManager, Application.persistentDataPath); // Se envía el pathManager y la ruta de guardado

        PTXT = new PersistenceTXT(pathsManager, Application.persistentDataPath); // Se envía el pathManager y la ruta de guardado
    }




    /// <summary>
    /// Creates a Kahoot JSON and its empty leaderboard XML
    /// -JSON y XML creados -> true ID generado
    /// -JSON fallido -> false Vacío
    /// -JSON creado, XML fallido -> false ID generado
    /// </summary>
    /// <param name="kahoot"></param>
    /// <param name="kahootId"></param>
    /// <returns></returns>
    public bool CreateKahoot(KahootDTO kahoot, out string kahootId)
    {
        kahootId = string.Empty;

        bool created = JSON.CreateKahoot(kahoot, out kahootId);

        if (created)
        {
            LeaderboardDTO leaderboard = new LeaderboardDTO
            {
                kahootId = kahootId,
                kahootTitle = kahoot.title,
                entries = new List<LeaderboardEntryDTO>()
            };

            bool leaderboardCreated = XML.SaveLeaderboard(leaderboard);

            if (!leaderboardCreated)
            {
                Debug.LogWarning(
                    $"[KahootPersistance] Kahoot JSON was created, but its leaderboard XML could not be saved. ID: {kahootId}"
                );

                created = false;
            }
        }

        return created;
    }
}
