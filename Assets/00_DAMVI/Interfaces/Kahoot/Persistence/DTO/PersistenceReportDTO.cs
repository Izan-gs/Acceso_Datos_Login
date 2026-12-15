using System;

[Serializable]
public class PersistenceReportDTO
{
    public string system;
    public string fileName;
    public string errorType;
    public string description;
    public string exceptionMessage;
    public string dateTime;
}
