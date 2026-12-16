# Cinema Management System

A multi-page cinema booking and management application built in C# (.NET 10) with a WPF desktop interface, Entity Framework Core + SQLite persistence, and automated xUnit tests.

## Tech Stack

* **Language & Runtime:** C# / .NET 10
* **Backend & Web API:** ASP.NET Core Web API, Dependency Injection, OpenAPI
* **Desktop UI:** WPF (XAML, multi-page Frame navigation)
* **Database & ORM:** Entity Framework Core with SQLite (EnsureCreated, relational foreign keys, cascading deletes)
* **Testing:** xUnit (IDisposable isolated per-test SQLite databases)

## Solution Architecture

The solution is structured into four distinct projects:

* **`Cinema.Core` (Class Library):** Contains the UI-independent domain models (`Movie`, `CinemaScreen`, `Screening`, `Booking`), core business logic (`FullCinema`), and the `CinemaDbContext` data access layer.
* **`Cinema` (WPF Desktop App):** A multi-page XAML desktop interface using `Frame` navigation for browsing films, viewing dynamic seat maps, booking seats, cancelling tickets, and managing cinema operations.
* **`Cinema.Api` (ASP.NET Core Web API):** A RESTful HTTP API exposing the shared `Cinema.Core` backend via Dependency Injection, Request DTOs, and OpenAPI documentation.
* **`Cinema.Tests` (xUnit Test Project):** Automated test suite verifying seat pricing, double-booking prevention, row capacity validation, and refund calculations against isolated per-test SQLite databases.

Key Features

 * **Movie Browsing & Search:** View currently showing films and filter by title, genre, or age rating.
 * **Chronological Screening Schedule:** Automatically sorted showtimes across multiple cinema screens.
 * **Dynamic Seat Map & Tiered Pricing:** Generates seat layouts dynamically for any screen size, pricing front rows (Cheap), middle rows (Standard), and back two rows (VIP) differently.
 * **Group Seat Booking & Validation:** Books adjacent seats together, prevents double-booking or row overflow, and generates a unique Guid booking reference.
 * **Smart Booking Cancellation:** Looks up active bookings by customer name (falling back to Guid ID if duplicate names exist), processes a 50% refund, updates screening revenue, and reopens seats in SQLite.
 * **Admin Dashboard:** Add or remove movies, custom-sized screens, and screenings with cascading cleanup, change cinema name and admin password, plus view per-screening and total cinema revenue reports.

 ## REST API Endpoints (`Cinema.Api`)

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/cinema/movies` | Retrieve all movies |
| `POST` | `/api/cinema/movies` | Add a new movie |
| `DELETE` | `/api/cinema/movies/{id}` | Remove a movie and cascade-delete its screenings and bookings |
| `GET` | `/api/cinema/screens` | Retrieve all cinema screens |
| `POST` | `/api/cinema/screens` | Add a new screen with custom row and column dimensions |
| `DELETE` | `/api/cinema/screens/{id}` | Remove a screen and its scheduled screenings |
| `GET` | `/api/cinema/screenings` | Retrieve all screenings sorted chronologically |
| `POST` | `/api/cinema/screenings` | Schedule a new screening for an existing movie and screen |
| `DELETE` | `/api/cinema/screenings/{id}` | Remove a screening and its associated bookings |
| `GET` | `/api/cinema/bookings` | Retrieve all bookings |
| `POST` | `/api/cinema/bookings` | Book adjacent seats for a screening (`CreateBookingRequest`) |
| `DELETE` | `/api/cinema/bookings/{id}` | Cancel an active booking, issue a 50% refund, and reopen seats |
| `GET` | `/api/cinema/revenue` | Retrieve per-screening and total cinema revenue |

## Disclaimer
I made this project while still learning, the Cinema.core and Cinema folders were made by myself as a base, then I used AI to help me on Cinema.Tests and Cinema.Api so I could learn how unit testing and api work, and how to properly format a README file.
