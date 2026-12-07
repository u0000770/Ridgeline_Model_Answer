# Ridgeline Adventures Trip Management (Parallel Model Answer)

An intranet prototype for Ridgeline Adventures staff to manage outdoor activity trips, participants, instructors, sites and kit hire.

This solution has the **same architecture as the Apex Events model answer**, applied to a different domain. A Razor Pages application uses a given web service, and a separate Web API is built from scratch.

| Project | Type | Purpose | Apex equivalent |
|---|---|---|---|
| Ridgeline.Trips | ASP.NET Core Razor Pages | Trips, participants, instructors and instructor assignments. Uses Ridgeline.Sites over HTTP. | Apex.Events |
| Ridgeline.KitHire | ASP.NET Core Web API | Kit items, kit packs and kit bookings (an independent service). | Apex.Catering |
| Ridgeline.Sites | ASP.NET Core Web API | The **given** sites service: activity types, sites, availability and permits. | Apex.Venues |

**Tools:** Visual Studio 2022, .NET 8, Entity Framework Core 8 (SQLite, code first), ASP.NET Core Identity, Swagger, DB Browser for SQLite.

## Getting Started

1. Open `Source/Ridgeline.sln` in Visual Studio 2022.
2. Right-click the solution, choose **Configure Startup Projects... > Multiple startup projects**, and set all three projects to **Start**.
3. Press **F5**. When each project starts in the Development environment, its `DbTestDataInitializer`:
   - applies the migrations in `Data/Migrations`, which does the same job as `Update-Database`, and
   - adds test data if the database is empty.

   The databases are created in the *My Documents* folder as `Ridgeline.Sites.db`, `Ridgeline.KitHire.db` and `Ridgeline.Trips.db`. To reset the test data, delete a database file and run the project again.
4. If the browser warns about the development HTTPS certificate, run `dotnet dev-certs https --trust` once.

The `InitialCreate` migrations are included. If the model is changed, add a new migration in the **Package Manager Console**, setting the *Default project* first:

```
Add-Migration <Name> -OutputDir Data/Migrations
Update-Database
```

### Test users (password `Password1!`)

| User | Role | Can do |
|---|---|---|
| manager@ridgeline.com | Manager | Everything, including creating and editing instructors |
| senior@ridgeline.com | SeniorInstructor | Assign and remove instructors, and anonymise participants |
| office@ridgeline.com | (none) | All other functions |

### Service URLs

| Service | URL |
|---|---|
| Ridgeline.Trips | `https://localhost:7211` |
| Ridgeline.Sites | `https://localhost:7288/api/ActivityTypes`. The Trips app reads this address from `Ridgeline.Trips/appsettings.Development.json`. |
| Ridgeline.KitHire | `https://localhost:7212/swagger` |

`Ridgeline.Sites.http` and `Ridgeline.KitHire.http` contain example requests for each API.

## Domain Mapping (Apex → Ridgeline)

| Apex | Ridgeline | Shape kept |
|---|---|---|
| `Event` (Title, Date, 3-char `EventTypeId`, `VenueReference`, `IsCancelled`) | `Trip` (Title, Date, 3-char `ActivityTypeId`, `PermitReference`, `IsCancelled`) | Loosely coupled type code, an external reference, and soft delete with a global query filter |
| `Guest` | `Participant` | Holds personal data, so it has an Anonymise page |
| `GuestBooking` (+ `Attended`) | `TripBooking` (+ `Attended`) | Composite key with extra data |
| `Staff` (+ `IsFirstAider`) | `Instructor` (+ `IsLeadInstructor`) | A qualification flag that drives a warning |
| `Staffing` | `Assignment` | Composite key, no extra data |
| Staffing ratio 1 : 10 guests | Instructor ratio 1 : 8 participants | Ratio warning |
| Venues: EventType, Venue, Suitability, Availability (cost per hour), Reservation | Sites: ActivityType, Site, Suitability, Availability (daily fee), Permit | Same endpoints: `GET ActivityTypes`, `GET Availability`, `GET/POST/DELETE Permits` |
| Catering: FoodItem, Menu, MenuFoodItem, FoodBooking | KitHire: KitItem, KitPack, PackKitItem, KitBooking | Named actions `AddKitItem` / `RemoveKitItem`, and a pack with bookings can't be deleted |
| Roles: Manager, TeamLeader | Roles: Manager, SeniorInstructor | Same split of permissions |

## Design Overview

- **Data access:** each project has one `DbContext` and its own SQLite database (code first). Composite keys and relationships are configured with the Fluent API in `OnModelCreating`.
- **Layering:** Page Models handle the UI. `Services/SiteService` holds all the HTTP calls to Ridgeline.Sites (the Service Layer pattern). DTOs (`Dtos`) carry data between the services. The view model `ViewModels/TripVM` shapes trip data for display and holds the warning rules.
- **Dependency Injection:** the DbContext, `SiteService` (registered with `AddHttpClient`) and `DbTestDataInitializer` are registered in `Program.cs`.
- **Security:** ASP.NET Core Identity (individual accounts) with roles.
  - Every application folder requires a login (`AuthorizeFolder`).
  - Role checks use `[Authorize(Roles = ...)]`.
  - The role names are kept as constants in `Roles.cs`.
- **Nullable reference types** are enabled in every project. DbSets are declared as `=> Set<T>()`, so the solution builds with no warnings.

## Business Rules

- A trip cannot be created in the past. When a trip is edited, only its title can change, because the permit depends on the date and activity.
- **Find a Site** searches by activity and date range, then opens *Create Trip* with the activity, date and site filled in. The site is reserved when the trip is saved.
- **Reserve Site** reserves the new site first and then releases the old one, so a trip is never left without a site.
- **Cancelling** a trip:
  - releases its permit (if the Sites service is down, nothing is cancelled),
  - removes its instructor assignments, and
  - soft-deletes the trip.
- An instructor is *available* if they are not already on this trip and are not working on another trip on the same date. This is checked on GET and again on POST.
- Warnings appear on the trip list, on trip details and on the assignments page:
  - **no lead instructor** is assigned, or
  - there are **fewer than 1 instructor per 8 participants**.
- Bookings can only be cancelled for trips today or in the future. This is checked on the server, not just by hiding the link.
- A participant's attendance is registered (or undone) from the trip's participant list.

## Key Problems, Alternatives and Justification

| Problem | Chosen solution | Alternative(s) | Justification |
|---|---|---|---|
| Returning entities from an API causes object cycles and exposes the data model | DTOs with a static `FromModel` method | Return entities with `ReferenceHandler.IgnoreCycles`; anonymous types | DTOs separate the service interface from the database and send only what is needed [1] |
| Adding an item to, or removing it from, a pack (composite key) | Named actions `POST api/KitPacks/AddKitItem` and `DELETE api/KitPacks/RemoveKitItem` | A separate `PackKitItems` controller; nested routes such as `api/KitPacks/{id}/KitItems/{itemId}` | The intent is clear in Swagger, and it matches the Catering service |
| Activity types, availability and permits live in another service | A `SiteService` class using `HttpClient`, with URLs in `appsettings` | Calling `HttpClient` directly in each Page Model | One place for the service code, and the URLs can change per environment without code changes [2][3] |
| The web service may be unavailable | Each Page Model catches `HttpRequestException` and shows a friendly message | A global exception page only; retry policies (Polly) | Users can keep using pages that don't need the service, so there are no unhandled exceptions |
| Cancelling a trip but keeping its history | Soft delete (`IsCancelled`) with a global query filter `HasQueryFilter`, plus matching filters on the link tables | Hard delete; adding `Where(!IsCancelled)` to every query | A global filter can't be forgotten in a query, and the link-table filters stop EF Core's "required end of a relationship" warning [4] |
| Removing personal data but keeping participant counts and attendance | Pseudonymise the name and email with a random token (anonymise) | Delete the participant and their bookings; generalise the data | Meets the GDPR right to erasure while keeping trip statistics [5] |
| Restricting operations by job role | Identity roles, `[Authorize(Roles = ...)]`, and role-name constants | Policy-based authorisation; an external identity provider | Works offline with no external account, maps directly onto the requirements, and the constants prevent typos [6] |
| Editing a trip except its date and activity | Load the stored trip and copy only the title | A view model with only the title; `[BindNever]` | Prevents over-posting with very little code |
| Instructor warnings shown on several pages | Read-only properties on `TripVM`, built with `TripVM.FromTrip` | A separate business service class; repeating the rules on each page | One place for the rules, so every page agrees |
| Overloading versus new named methods | New named methods (`RequestPermitAsync`, `ReleasePermitAsync`) | One overloaded `Permit(...)` method | The names describe the action, so Page Model code is easier to read |
| Test data going stale | Sites availability is seeded relative to *today* at start-up | Fixed dates in `HasData` (as in Apex.Venues) | There are always bookable dates, however long after creation the database is used |
| First-run setup | `Database.MigrateAsync()` in each `DbTestDataInitializer` | Asking users to run `Update-Database` for every project | The solution works straight after cloning, and Package Manager Console commands still work |

## Assumptions

- Instructors are *available* if they are not working on another trip on the same date.
- Participant bookings can only be cancelled for trips today or in the future.
- "Permanently delete" a participant is implemented as anonymising them, which Senior Instructors and Managers can do.
- The Trips app doesn't book kit. Ridgeline.KitHire is tested with Swagger or the `.http` file, as Apex.Catering was.
- Site capacity is shown but not enforced when participants are booked.

## References

1. Microsoft (2024) *Create Data Transfer Objects (DTOs)*. https://learn.microsoft.com/en-us/aspnet/web-api/overview/data/using-web-api-with-entity-framework/part-5
2. Microsoft (2024) *Make HTTP requests using IHttpClientFactory in ASP.NET Core*. https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
3. Microsoft (2024) *Configuration in ASP.NET Core*. https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration
4. Microsoft (2024) *Global Query Filters*. https://learn.microsoft.com/en-us/ef/core/querying/filters
5. ICO (2024) *Anonymisation and pseudonymisation*. https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/data-sharing/anonymisation/
6. Microsoft (2024) *Role-based authorization in ASP.NET Core*. https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles
