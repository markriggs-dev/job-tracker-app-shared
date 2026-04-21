namespace JobTracker.Shared.Events;

public record JobStatusChangedEvent(
    Guid JobReqId,
    string UserId,
    string PreviousStatus,
    string NewStatus,
    DateTimeOffset OccurredAt
);
