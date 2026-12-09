# EventEase — Blazor Event Management Application

EventEase is a Blazor web application built across three development activities using **Microsoft Copilot**. It allows users to browse events, edit event details via two-way data binding, register for events with validated forms, maintain session state, and track event attendance.

---

## Features

- **Event Card Component (`EventCard.razor`)**: Reusable component displaying event title, date, and location with two-way data binding (`@bind-*`) for live updates.
- **Client-Side Routing**: Configured `@page` routes for event listings, event details, registration, and attendance views, including fallback handling for invalid routes.
- **Input Validation & Performance Optimization**: Form validation using `EditForm`, `DataAnnotationsValidator`, and `ValidationMessage`, paired with optimized component rendering and defensive null/route checks.
- **Registration & Session Management**: User registration workflow that validates attendee details and persists active user session state across components.
- **Attendance Tracker**: Real-time tracking of registered attendees and attendance status per event.

---

## Project Structure

```text
EventEase/
├── Components/
│   ├── Pages/
│   │   ├── Home.razor              # Event listing and overview
│   │   ├── EventDetails.razor      # Detailed view and routing parameters
│   │   ├── Register.razor          # Validated event registration form
│   │   └── Attendance.razor        # Attendance tracking view
│   └── Shared/
│       └── EventCard.razor         # Reusable event card with two-way binding
├── Models/
│   ├── EventModel.cs               # Event properties and validation attributes
│   └── RegistrationModel.cs        # Attendee registration data model
├── Services/
│   └── UserSessionService.cs       # Scoped state management for user sessions & attendance
└── Program.cs                      # Service registration and app configuration
