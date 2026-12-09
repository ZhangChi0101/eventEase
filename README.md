# EventEase — Blazor Event Management

EventEase is a Blazor Web App for discovering and managing community events. It includes editable event cards, routed event details, validated registration, session-scoped attendee state, and an attendance check-in view.

## Run locally

Requires the .NET 11 SDK.

```sh
dotnet run
```

## Features

- Browse seeded events and edit event details with a reusable `EventCard` two-way bound to its parent.
- View `/events/{EventId:int}` details and get a helpful fallback when an event ID is unknown.
- Register with a validated `EditForm`; attendee names and email addresses are checked before submission.
- Retain registrations and attendance state across pages in the scoped `UserSessionService`.
- Track registered participants and check-in counts at `/events/{EventId:int}/attendance`.

Event and attendee state is in-memory and scoped to a Blazor Server circuit; it resets when that session ends.
