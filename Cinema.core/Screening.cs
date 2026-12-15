using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Cinema
{
    public class Screening
    {
        private readonly string _connectionString;
        public Guid ID { get; set; } = Guid.NewGuid();
        public Guid MovieID { get; set; }
        public Movie Film { get; set; } = null!;
        public Guid ScreenID { get; set; }
        public CinemaScreen Screen { get; set; } = null!;
        public TimeOnly Time { get; set; }
        [NotMapped]
        [JsonIgnore]
        public bool[,] Seating { get; private set; } = new bool[0,0];
        public decimal TotalRevenue { get; set; }

        public Screening() { }

        public Screening(Movie film, CinemaScreen screen, TimeOnly time)
        {
            Film = film;
            Screen = screen;
            Time = time;
            Seating = new bool[screen.Rows, screen.Cols];
        }

        public void RebuildSeating(IEnumerable<Booking> screeningBookings)
        {
            Seating = new bool[Screen.Rows, Screen.Cols];
            foreach (Booking booking in screeningBookings.Where(b => !b.IsCancelled))
            {
                int rowIndex = char.ToUpper(booking.Row) - 'A';
                int colIndex = booking.StartSeat - 1;
                for (int i = 0; i < booking.GroupSize; i++)
                {
                    Seating[rowIndex, colIndex + i] = true;
                }
            }
        }

        public override string ToString()
        {
            return $"Film: {Film.Title} | Screen: {Screen.Name} | Time: {Time}";
        }

        public string ShowSeats()
        {
            char[] rowLetters = new char[Screen.Rows];
            

            for (int i = 0; i < Screen.Rows; i++)
            {
                rowLetters[i] = (char)('A' + i);
            }


            string seatingPlan = $"               {Screen.Name}\n";

            for (int row = 0; row < Seating.GetLength(0); row++)
            {
                seatingPlan += $"\n{rowLetters[row]}  ";

                for (int col = 0; col < Seating.GetLength(1); col++)
                {
                    if (Seating[row, col])
                    {
                        seatingPlan += "X  ";
                    }
                    else
                    {
                        seatingPlan += "O  ";
                    }
                }
                if (row <= 1)
                {
                    seatingPlan += "   Cheap £7.26";
                }
                else if (row >= Screen.Rows - 2)
                {
                    seatingPlan += "   VIP £15.46";
                }
                else
                {
                    seatingPlan += "   Standard £10.35";
                }
            }

            seatingPlan += "\n\n   ";

            for(int i = 0; i < Screen.Cols; i++)
            {
                if(i > 7)
                {
                    seatingPlan += $"{(i + 1)} ";
                }
                else
                {
                    seatingPlan += $"{(i + 1)}  ";
                }
                
            }



            return seatingPlan;
        }


        public string CancelBooking(Booking booking, string connectionString = "Data Source=Cinema.db")
        {
            if (!booking.IsCancelled)
            {
                booking.IsCancelled = true;

                decimal refund = booking.TotalPaid / 2;

                TotalRevenue -= refund;

                if(Seating.GetLength(0) > 0)
                {
                    for (int i = 0; i < booking.GroupSize; i++)
                    {
                        Seating[char.ToUpper(booking.Row) - 'A', (booking.StartSeat - 1) + i] = false;
                    }
                }
                

                using CinemaDbContext db = new CinemaDbContext(connectionString);
                Booking? dbBooking = db.Bookings.FirstOrDefault(b => b.ID == booking.ID);
                Screening? dbScreening = db.Screenings.FirstOrDefault(s => s.ID == this.ID);

                if(dbBooking != null && dbScreening != null)
                {
                    dbBooking.IsCancelled = true;
                    dbScreening.TotalRevenue -= refund;
                    db.SaveChanges();
                }

                return $"The booking by {booking.CustomerName} has been cancelled and given a refund of {refund:C}";
            }
            else
            {
                return $"The booking by {booking.CustomerName} has already been cancelled";
            }

        }

        public string AdminReport()
        {
            return $"Total Revenue: {TotalRevenue:C}";
        }
    }
}
