using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class FullCinema
    {
        public List<Movie> Movies
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext();
                return db.Movies.ToList();
            }
        }
        public  List<CinemaScreen> Screens
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext();
                return db.Screens.ToList();
            }
        }
        public List<Screening> Screenings
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext();
                List<Screening> screenings = db.Screening
                    .Include(s => s.Film)
                    .Include(s => s.Screen)
                    .ToList()
                    .OrderBy(s => s.Time)
                    .ToList();

                var allActiveBookings = db.Bookings.Where(b => !b.IsCancelled).ToList();

                foreach(Screening? screening in screenings)
                {
                    screening.RebuildSeating(allActiveBookings.Where(b => b.ScreeningID == screening.ID));
                }

                return screenings;
            }
        }
        public List<Booking> Bookings
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext();
                return db.Bookings
                    .Include(b => b.ScreeningDetails)
                    .ThenInclude(s => s.Film)
                    .Include(b => b.ScreeningDetails)
                    .ThenInclude(s => s.Screen)
                    .ToList();
            }
        }
        public string Name { get; set; }

        public FullCinema(string name)
        {
            Name = name;

            using var db = new CinemaDbContext();
            db.Database.EnsureCreated();

            if (!db.Movies.Any())
            {
                Movie m1 = new Movie("The Clockwork Archipelago", "Steampunk Adventure", 124, "PG");
                Movie m2 = new Movie("Static on Channel 9", "Psychological Thriller", 108, "15");
                Movie m3 = new Movie("Barnaby’s Biscuit Heist", "Animated Family Comedy", 192, "U");
                Movie m4 = new Movie("Ashes of the Red Star", "Sci-Fi Noir", 141, "18");
                db.Movies.AddRange(m1, m2, m3, m4);

                CinemaScreen s1 = new CinemaScreen("Screen 1", 10, 12);
                CinemaScreen s2 = new CinemaScreen("Screen 2", 10, 12);
                CinemaScreen s3 = new CinemaScreen("Screen 3", 10, 12);
                CinemaScreen s4 = new CinemaScreen("Screen 4", 10, 12);
                db.Screens.AddRange(s1, s2, s3, s4);

                db.Screenings.AddRange(
                new Screening(Movies[0], Screens[0], new TimeOnly(21, 00)),
                new Screening(Movies[1], Screens[1], new TimeOnly(12, 00)),
                new Screening(Movies[2], Screens[2], new TimeOnly(17, 30)),
                new Screening(Movies[3], Screens[3], new TimeOnly(16, 00)),
                new Screening(Movies[0], Screens[2], new TimeOnly(13, 00)),
                new Screening(Movies[2], Screens[0], new TimeOnly(19, 30)),
                new Screening(Movies[3], Screens[1], new TimeOnly(15, 00)),
                new Screening(Movies[1], Screens[3], new TimeOnly(20, 30)),
                new Screening(Movies[3], Screens[2], new TimeOnly(11, 00))
                );

                db.SaveChanges();
            }
            

        }

        public string GetRevenueReport()
        {
            decimal cinemaRevenue = 0;
            string individualScreeningRevenue = "";
            foreach (Screening screening in Screenings)
            {
                cinemaRevenue += screening.TotalRevenue;
                individualScreeningRevenue += $"\n{screening.ToString()}\n{screening.TotalRevenue:C}";
            }

            return $"{individualScreeningRevenue}\n\nTotal Revenue for {Name}: {cinemaRevenue:C}";
        }

        public string AddMovie(string title, string genre, int runtime, string ageRaging)
        {
            Movies.Add(new Movie(title, genre, runtime, ageRaging));

            return $"{title} has been added to {Name}'s movies";
        }

        public string RemoveMovie(Movie movie)
        {
            string movieTitle = movie.Title;

            Screenings.RemoveAll(screening => screening.Film.Title == movieTitle);

            Movies.Remove(movie);

            return $"{movieTitle} has been removed from {Name}'s movies along with and screening of that film";
        }

        public string AddScreen(string screenName, int rowAmount, int columnAmount)
        {
            Screens.Add(new CinemaScreen(screenName, rowAmount, columnAmount));

            return $"{screenName} with {rowAmount} rows and {columnAmount} columns has been added to {Name}";
        }

        public string RemoveScreen(CinemaScreen screen)
        {
            string screenName = screen.Name;

            Screenings.RemoveAll(screening => screening.Screen.Name == screenName);

            Screens.Remove(screen);

            return $"{screenName} has been removed from {Name}'s screens along with any screenings in that screen";
        }

        public string AddScreening(Movie movie, CinemaScreen screen, TimeOnly time)
        {
            Screenings.Add(new Screening(movie, screen, time));

            Screenings.Sort((a, b) => a.Time.CompareTo(b.Time));

            return $"a screening for {movie.Title} has been added on screen {screen.Name} at {time}";
        }

        public string RemoveScreening(Screening screening)
        {

            string screeningMovie = screening.Film.Title;
            TimeOnly screeningTime = screening.Time;
            string screeningScreen = screening.Screen.Name;

            Screenings.Remove(screening);

            return $"Screening for {screeningMovie} at {screeningTime} in {screeningScreen} has been removed from {Name}";
        }

        public string GetSchedule()
        {
            if (Screenings.Count == 0)
            {
                return "No screenings scheduled";
            }
            int screeningNum = 0;
            string schedule = "";
            foreach (Screening screening in Screenings)
            {
                screeningNum++;
                schedule += $"{screeningNum}. {screening.ToString()}\n\n";
            }
            return schedule;
        }



        public string GetMovies()
        {
            string listOfMovies = "";
            foreach (Movie movie in Movies)
            {
                listOfMovies += $"{movie.ToString()}\n\n";
            }
            return listOfMovies;
        }

        public string GetScreens()
        {
            string listofScreens = "";
            foreach (CinemaScreen screen in Screens)
            {
                listofScreens += $"\n{screen.Name}";
            }
            return listofScreens;
        }

        public string SearchMoviesTitle(string query)
        {
            query = query.ToLower().Trim();
            string results = "";

            foreach (Movie movie in Movies)
            {
                if (query == movie.Title.ToLower().Trim())
                {
                    results += $"{movie.ToString()}\n";
                }
            }
            if (results == "")
            {
                return "No movie found";
            }
            return results;
        }

        public string SearchMoviesGenre(string query)
        {
            query = query.ToLower().Trim();
            string results = "";

            foreach (Movie movie in Movies)
            {
                if (query == movie.Genre.ToLower().Trim())
                {
                    results += $"{movie.ToString()}\n";
                }
            }
            if (results == "")
            {
                return "No movie found";
            }
            return results;
        }

        public string SearchMoviesAgeRating(string query)
        {
            query = query.ToLower().Trim();
            string results = "";

            foreach (Movie movie in Movies)
            {
                if (query == movie.AgeRating.ToLower().Trim())
                {
                    results += $"{movie.ToString()}\n";
                }
            }

            if (results == "")
            {
                return "No movie found";
            }
            return results;
        }

        public string CreateBooking(Screening screening, string customerName, int numOfPeople, char row, int col)
        {

            row = char.ToUpper(row);

            int rowIndex = (int)row - (int)'A';
            int colIndex = col - 1;

            if (rowIndex <= -1 || colIndex < 0 || colIndex >= screening.Seating.GetLength(1) || numOfPeople < 1 || numOfPeople > screening.Seating.GetLength(1))
            {
                return "Invalid seat selection";
            }

            if (colIndex + numOfPeople > screening.Seating.GetLength(1))
            {
                return "Not enough seats in row for size of your group";
            }

            for (int i = 0; i < numOfPeople; i++)
            {
                if (screening.Seating[rowIndex, colIndex + i])
                {
                    return "One or more of these seats are already booked";
                }
            }

            for (int i = 0; i < numOfPeople; i++)
            {
                screening.Seating[rowIndex, colIndex + i] = true;
            }

            decimal totalCost = CalculatePrice(numOfPeople, rowIndex, screening.Screen.Rows);

            screening.TotalRevenue += totalCost;

            Bookings.Add(new Booking(customerName, screening, row, col, numOfPeople, totalCost));

            return $"You have booked {numOfPeople} seat(s) in row {char.ToUpper(row)} starting at seat {col} for {totalCost:C}\nBooking ID: {Bookings[Bookings.Count - 1].ID}";

        }

        private decimal CalculatePrice(int numOfPeople, int rowIndex, int totalRows)
        {
            if (rowIndex <= 1)
            {
                return numOfPeople * 7.26m;
            }
            else if (rowIndex >= totalRows - 2)
            {
                return numOfPeople * 15.46m;
            }
            else
            {
                return numOfPeople * 10.35m;
            }
        }
    }
}
