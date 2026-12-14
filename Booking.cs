using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class Booking
    {
        public Guid ID { get; private set; } = Guid.NewGuid();
        public string CustomerName { get; set; } = string.Empty;
        public Guid ScreeningID { get; set; } 
        public Screening ScreeningDetails { get; set; } = null!;
        public char Row { get; set; }
        public int StartSeat { get; set; }
        public int GroupSize { get; set; }
        public decimal TotalPaid { get; set; }
        public bool IsCancelled { get; set; } = false;

        public Booking() { }

        public Booking(string customerName, Screening screeningDetails, char row, int startSeat, int groupSize, decimal totalPaid)
        {
            CustomerName = customerName;
            ScreeningDetails = screeningDetails;
            ScreeningID = screeningDetails.ID;
            Row = row;
            StartSeat = startSeat;
            GroupSize = groupSize;
            TotalPaid = totalPaid;
        }

        public override string ToString()
        {
            if (IsCancelled)
            {
                return $"Booking name: {CustomerName} | Screening: {ScreeningDetails.ToString()} \n Group size {GroupSize} | Row: {Row} | Starting from seat {StartSeat} | Has been cancelled with a refund of {(TotalPaid / 2):C}";
            }
            else
            {
                return $"Booking name: {CustomerName} | Screening: {ScreeningDetails.ToString()} \n Group size {GroupSize} | Row: {Row} | Starting from seat {StartSeat} | Total: {TotalPaid:C}";
            }

        }


    }
}

