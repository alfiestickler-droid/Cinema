using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class Screening
    {
        public Movie Film { get; set; }
        public CinemaScreen Screen { get; set; }
        public TimeOnly Time { get; set; }
        public bool[,] Seating { get; private set; }
        public decimal TotalRevenue { get; set; }

        public Screening(Movie film, CinemaScreen screen, TimeOnly time)
        {
            Film = film;
            Screen = screen;
            Time = time;
            Seating = new bool[screen.Rows, screen.Cols];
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


        public string CancelBooking(Booking booking)
        {
            if (!booking.IsCancelled)
            {
                booking.IsCancelled = true;

                decimal refund = booking.TotalPaid / 2;

                TotalRevenue -= refund;

                for (int i = 0; i < booking.GroupSize; i++)
                {
                    Seating[char.ToUpper(booking.Row) - 'A', (booking.StartSeat - 1) + i] = false;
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
