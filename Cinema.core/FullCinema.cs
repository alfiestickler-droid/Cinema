using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class FullCinema
    {

        public string Name { get; set; }
        private readonly string _connectionString;

        public FullCinema(string name, string connectionString = "Data Source=Cinema.db")
        {
            Name = name;
            _connectionString = connectionString;

            using CinemaDbContext db = new CinemaDbContext(_connectionString);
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
                new Screening(m1, s1, new TimeOnly(21, 00)),
                new Screening(m2, s2, new TimeOnly(12, 00)),
                new Screening(m3, s3, new TimeOnly(17, 30)),
                new Screening(m4, s4, new TimeOnly(16, 00)),
                new Screening(m1, s3, new TimeOnly(13, 00)),
                new Screening(m3, s1, new TimeOnly(19, 30)),
                new Screening(m4, s2, new TimeOnly(15, 00)),
                new Screening(m2, s4, new TimeOnly(20, 30)),
                new Screening(m4, s3, new TimeOnly(11, 00))
                );

                db.SaveChanges();
            }
        }

        public List<Movie> Movies
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext(_connectionString);
                return db.Movies.ToList();
            }
        }
        public  List<CinemaScreen> Screens
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext(_connectionString);
                return db.Screens.ToList();
            }
        }
        public List<Screening> Screenings
        {
            get
            {
                using CinemaDbContext db = new CinemaDbContext(_connectionString);
                List<Screening> screenings = db.Screenings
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
                using CinemaDbContext db = new CinemaDbContext(_connectionString);
                return db.Bookings
                    .Include(b => b.ScreeningDetails)
                    .ThenInclude(s => s.Film)
                    .Include(b => b.ScreeningDetails)
                    .ThenInclude(s => s.Screen)
                    .ToList();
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
            using CinemaDbContext db = new CinemaDbContext(_connectionString);

            db.Movies.Add(new Movie(title, genre, runtime, ageRaging));

            db.SaveChanges();

            return $"{title} has been added to {Name}'s movies";
        }

        public string RemoveMovie(Movie movie)
        {
            using CinemaDbContext db = new CinemaDbContext(_connectionString);
            Movie? dbMovie = db.Movies.FirstOrDefault(m => m.ID == movie.ID);

            if(dbMovie == null)
            {
                return "Movie Not Found";
            }

            string movieTitle = dbMovie.Title;

            List<Screening> relatedScreenings = db.Screenings.Where(s => s.MovieID == movie.ID).ToList();
            List<Guid> screeningIds = relatedScreenings.Select(s => s.ID).ToList();

            List<Booking> relatedBookings = db.Bookings.Where(b => screeningIds.Contains(b.ScreeningID)).ToList();
            db.Bookings.RemoveRange(relatedBookings);

            db.Screenings.RemoveRange(relatedScreenings);
            db.Movies.Remove(dbMovie);
            db.SaveChanges();

            return $"{movieTitle} has been removed from {Name}'s movies along with and screening of that film";
        }

        public string AddScreen(string screenName, int rowAmount, int columnAmount)
        {
            using CinemaDbContext db = new CinemaDbContext(_connectionString);

            db.Screens.Add(new CinemaScreen(screenName, rowAmount, columnAmount));

            db.SaveChanges();

            return $"{screenName} with {rowAmount} rows and {columnAmount} columns has been added to {Name}";
        }

        public string RemoveScreen(CinemaScreen screen)
        {
            using CinemaDbContext db = new CinemaDbContext(_connectionString);
            CinemaScreen? dbScreen = db.Screens.FirstOrDefault(s => s.ID == screen.ID);

            if(dbScreen == null)
            {
                return "Screen Not Found";
            }

            string screenName = dbScreen.Name;

            List<Screening> relatedScreenings = db.Screenings.Where(s => s.ScreenID == dbScreen.ID).ToList();
            List<Guid> screeningIds = relatedScreenings.Select(s => s.ID).ToList();

            List<Booking> relatedBookings = db.Bookings.Where(b => screeningIds.Contains(b.ScreeningID)).ToList();
            db.Bookings.RemoveRange(relatedBookings);

            db.Screenings.RemoveRange(relatedScreenings);
            db.Screens.Remove(dbScreen);
            db.SaveChanges();

            return $"{screenName} has been removed from {Name}'s screens along with any screenings in that screen";
        }

        public string AddScreening(Movie movie, CinemaScreen screen, TimeOnly time)
        {
            using CinemaDbContext db = new CinemaDbContext(_connectionString);

            Movie? dbMovie = db.Movies.FirstOrDefault(m => m.ID == movie.ID);
            CinemaScreen? dbScreen = db.Screens.FirstOrDefault(s => s.ID == screen.ID);

            if (dbMovie == null || dbScreen == null)
            {
                return "Movie or screen not found";
            }

            db.Screenings.Add(new Screening(dbMovie, dbScreen, time));

            db.SaveChanges();

            return $"a screening for {movie.Title} has been added on screen {screen.Name} at {time}";
        }

        public string RemoveScreening(Screening screening)
        {

            using CinemaDbContext db = new CinemaDbContext(_connectionString);
            Screening? dbScreening = db.Screenings
                .Include(s => s.Film)
                .Include(s => s.Screen)
                .FirstOrDefault(s => s.ID == screening.ID);

            if(dbScreening == null)
            {
                return "Screening not found";
            }

            string info = $"Screening for {dbScreening.Film.Title} at {dbScreening.Time} in {dbScreening.Screen.Name}";

            List<Booking> relatedBookings = db.Bookings.Where(b => b.ScreeningID == screening.ID).ToList();
            db.Bookings.RemoveRange(relatedBookings);

            db.Screenings.Remove(dbScreening);
            db.SaveChanges();

            return $"{info} has been removed from {Name}";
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

            if(listOfMovies == "")
            {
                return "No movies found";
            }
            else
            {
                return listOfMovies;
            }
            
        }

        public string GetScreens()
        {
            string listofScreens = "";
            foreach (CinemaScreen screen in Screens)
            {
                listofScreens += $"\n{screen.Name}";
            }

            if (listofScreens == "")
            {
                return "No screens found";
            }
            else
            {
                return listofScreens;
            }
            
        }

        public string SearchMoviesTitle(string query)
        {
            query = query.ToLower().Trim();
            string results = "";

            foreach (Movie movie in Movies)
            {
                if (movie.Title.ToLower().Contains(query))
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
                if (movie.Genre.ToLower().Contains(query))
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

            using CinemaDbContext db = new CinemaDbContext(_connectionString);
            Screening dbScreening = db.Screenings.First(s => s.ID == screening.ID);
            dbScreening.TotalRevenue += totalCost;

            Booking newBooking = new Booking(customerName, dbScreening, row, col, numOfPeople, totalCost);
            db.Bookings.Add(newBooking);
            db.SaveChanges();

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
