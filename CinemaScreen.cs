using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class CinemaScreen
    {
        public string Name { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }


        public CinemaScreen(string name, int rows, int cols)
        {
            Name = name;
            Rows = rows;
            Cols = cols;
        }
    }
}
