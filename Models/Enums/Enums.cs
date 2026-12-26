namespace incident_api;

public enum IncidentStatus
{
    Assigned,
    PendingAssigment,
    Completed,
    Open,
    InProgress,
    Resolved
}

public enum IncidentPriority
{
    Low,
    Medium,
    High,
    Critical
}
