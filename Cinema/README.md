# Cinema Management System

A multi-page cinema booking and management application built in C# (.NET 10) with a WPF desktop interface, Entity Framework Core + SQLite persistence, and automated xUnit tests.

## Tech Stack

* **Language & Runtime:** C# / .NET 10
* **Desktop UI:** WPF (XAML, multi-page Frame navigation)
* **Database & ORM:** Entity Framework Core with SQLite (EnsureCreated, relational foreign keys, cascading deletes)
* **Testing:** xUnit (IDisposable isolated per-test SQLite databases)

Key Features

 * **Movie Browsing & Search:** View currently showing films and filter by title, genre, or age rating.
 * **Chronological Screening Schedule:** Automatically sorted showtimes across multiple cinema screens.
 * **Dynamic Seat Map & Tiered Pricing:** Generates seat layouts dynamically for any screen size, pricing front rows (Cheap), middle rows (Standard), and back two rows (VIP) differently.
 * **Group Seat Booking & Validation:** Books adjacent seats together, prevents double-booking or row overflow, and generates a unique Guid booking reference.
 * **Smart Booking Cancellation:** Looks up active bookings by customer name (falling back to Guid ID if duplicate names exist), processes a 50% refund, updates screening revenue, and reopens seats in SQLite.
 * **Admin Dashboard:** Add or remove movies, custom-sized screens, and screenings with cascading cleanup, change cinema name and admin password, plus view per-screening and total cinema revenue reports.
