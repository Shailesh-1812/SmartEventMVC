# SmartEventMVC

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

An **ASP.NET Core MVC** web app for browsing and booking events. It is the front end for [SmartEventAPI](https://github.com/ShaileshXB/SmartEventAPI): every page talks to the API over `HttpClient`, and the logged-in user is kept in session.

## Features

- **Register and log in**: forms with validation; on login the user's id, name and role are stored in the session.
- **Events**: logged-in users see all events.
- **Admin tools**: users with the `Admin` role can add, edit and delete events, and view a dashboard with total bookings, revenue, users and events.
- **Bookings**: users book seats for an event, see their bookings, and cancel them.
- Role-aware Bootstrap 5 navbar with a welcome message and logout.

## Tech stack

| Layer | Technology |
| --- | --- |
| Framework | ASP.NET Core 8 MVC (Razor views) |
| Language | C# |
| UI | Bootstrap 5, jQuery validation |
| Data | REST calls to SmartEventAPI via `IHttpClientFactory` |
| State | ASP.NET Core session (in-memory cache) |

## Pages

| Controller | Actions |
| --- | --- |
| `User` | `Register` (default route), `Login`, `Logout` |
| `Event` | `Index`, `Create`, `Edit`, `Delete`, `AdminDisplay` |
| `Booking` | `Index`, `Create`, `Delete` |

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SmartEventAPI](https://github.com/ShaileshXB/SmartEventAPI) running at `https://localhost:7181`

### Run

```bash
git clone https://github.com/ShaileshXB/SmartEventMVC.git
cd SmartEventMVC
dotnet restore
dotnet run --launch-profile https
```

Open `https://localhost:7283`. The app starts on the Register page.

> The API base address is `https://localhost:7181/api/`, set in the controllers' constructors. Change it there if your API runs elsewhere.

## Project structure

```
SmartEventMVC/
├── Controllers/
│   ├── BookingController.cs   # user bookings
│   ├── EventController.cs     # events and admin dashboard
│   ├── HomeController.cs
│   └── UserController.cs      # register, login, logout
├── Models/                    # Event, Booking, User, Admin and DTOs
├── Views/
│   ├── Booking/               # Index, Create, Delete
│   ├── Event/                 # Index, Create, Edit, Delete, AdminDisplay
│   ├── User/                  # Login, Register
│   └── Shared/                # _Layout and partials
├── wwwroot/                   # CSS, JS and client libraries
├── Program.cs                 # MVC, HttpClient and session setup
└── appsettings.json
```
