using System;
using UnityEngine;

public class KahootEvents : Singleton<KahootEvents>
{
    public event Action KahootSaved;
    public event Action ReportCreated;

    protected override void Awake()
    {
        base.Awake();
    }

    // ---------------------------------------------------------
    // NOTIFICATIONS
    // ---------------------------------------------------------
    public void NotifyKahootSaved()
    {
        KahootSaved?.Invoke();
    }

    public void NotifyReportCreated()
    {
        ReportCreated?.Invoke();
    }

}
