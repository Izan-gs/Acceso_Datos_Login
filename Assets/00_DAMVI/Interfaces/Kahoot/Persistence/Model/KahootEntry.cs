public class KahootEntry
{
    public KahootDTO Kahoot { get; }
    public string KahootId { get; } // Basado en el nombre del archivo, relacionamos el JSON con el XML
    public bool IsUserCreated { get; }

    public KahootEntry(
        KahootDTO kahoot,
        string kahootId,
        bool isUserCreated)
    {
        Kahoot = kahoot;
        KahootId = kahootId;
        IsUserCreated = isUserCreated;
    }
}
