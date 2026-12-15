using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class CinemaScreen
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int Rows { get; set; }
        public int Cols { get; set; }

        public CinemaScreen() { }

        public CinemaScreen(string name, int rows, int cols)
        {
            Name = name;
            Rows = rows;
            Cols = cols;
        }
    }
}
