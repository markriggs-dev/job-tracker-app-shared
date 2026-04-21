# job-tracker-app-shared

Shared .NET library containing common contracts, DTOs, and event models used across all Job Tracker microservices. Published as an internal NuGet package.

## Contents

- **Contracts/** — API request/response DTOs shared between services
- **Events/** — Kafka event models published and consumed across services
- **Enums/** — Shared enumerations (JobStatus, ContactRoleType, ActivityType, ReminderType)
- **Exceptions/** — Common exception types

## Usage

Reference this package in each service:

```xml
<PackageReference Include="JobTracker.Shared" Version="1.0.0" />
```

## Key shared types

### Enums
- `JobStatus` — Discovered, Applied, InProgress, WaitingOnResponse, InterviewScheduled, OfferReceived, Closed, Withdrawn
- `ContactRoleType` — AgencyRecruiter, AgencyAccountManager, CompanyRecruiter, HiringManager, NetworkContact
- `ActivityType` — ApplicationSubmitted, RecruiterCall, Interview, FollowUpSent, OfferReceived, RejectionReceived, Other
- `ReminderType` — NoActivity, ExpiryApproaching, FollowUpDue

### Kafka event topics
- `job.status.changed`
- `job.application.submitted`
- `reminder.trigger.requested`
- `ai.parse.requested`
