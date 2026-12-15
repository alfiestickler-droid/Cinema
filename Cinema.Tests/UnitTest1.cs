namespace Cinema.Tests
{
    public class CinemaTests : IDisposable
    {

        private readonly string _testDbPath;
        private readonly string _connectionString;
        private readonly FullCinema _cinema;

        public CinemaTests()
        {
            //create a unique temp SQLight file for each test
            _testDbPath = Path.Combine(Path.GetTempPath(), $"cinema_test_{Guid.NewGuid()}.db");
            _connectionString = $"Data Source={_testDbPath}";
            _cinema = new FullCinema("Test Cinema", _connectionString);
        }

        [Fact]
        public void CreateBooking_ValidStandardSeats_BooksSeatAndCalculatesPrice()
        {
            //arrange
            Screening screening = _cinema.Screenings[0];

            //act
            string result = _cinema.CreateBooking(screening, "Alice", 2, 'D', 1);

            //assert
            Assert.Contains("£20.70", result);
            Screening updatedScreening = _cinema.Screenings.First(s => s.ID ==  screening.ID);
            Assert.True(updatedScreening.Seating[3, 0]);
            Assert.True(updatedScreening.Seating[3, 1]);
        }

        [Fact]
        public void CreateBooking_AlreadyBookedSeat_RejectDoubleBooking()
        {
            Screening screening = _cinema.Screenings[0];
            _cinema.CreateBooking(screening, "Alice", 1, 'A', 1);

            string result = _cinema.CreateBooking(screening, "Bob", 1, 'A', 1);

            Assert.Equal("One or more of these seats are already booked", result);
        }

        [Fact]
        public void CancelBooking_ActiveBooking_RefundHalfAndFreeSeats()
        {
            Screening screening = _cinema.Screenings[0];
            _cinema.CreateBooking(screening, "Alice", 2, 'D', 1);
            Booking booking = _cinema.Bookings.First();

            string result = booking.ScreeningDetails.CancelBooking(booking, _connectionString);

            Assert.Contains("£10.35", result);
            Assert.True(_cinema.Bookings.First().IsCancelled);

            Screening reloaded = _cinema.Screenings.First(s => s.ID == screening.ID);
            Assert.False(reloaded.Seating[3, 0]);
            Assert.False(reloaded.Seating[3, 1]);
        }

        [Fact]
        public void CreateMovie_AllFieldsFilled()
        {
            string result = _cinema.AddMovie("Dune", "Sci Fi", 145, "12A");

            Assert.Contains("Dune", result);
        }

        [Fact]
        public void VIP_Pricing()
        {
            Screening screening = _cinema.Screenings[0];

            string result = _cinema.CreateBooking(screening, "Alice", 1, 'J', 3);

            Assert.Contains("£15.46", result);
        }

        [Fact]
        public void Cheap_Pricing()
        {
            Screening screening = _cinema.Screenings[0];

            string result = _cinema.CreateBooking(screening, "Alice", 1, 'B', 3);

            Assert.Contains("£7.26", result);
        }

        [Fact]
        public void Booking_ExceedingRowWidth()
        {
            Screening screening = _cinema.Screenings[0];

            string result = _cinema.CreateBooking(screening, "Alice", 7, 'J', 9);

            Assert.Contains("Not enough seats in row for size of your group", result);
        }
        
        public void Dispose()
        {
            //clean temp SQLite database file after each test
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(_testDbPath))
            {
                File.Delete(_testDbPath);
            }
        }
       
    }
}
