using System;
using System.Collections.Generic;
using System.Linq;

namespace GICCinemas.Domain.Entities
{
    public class Movie
    {
        public Guid MovieId { get; private set; }
        public string Name { get; private set; }
        public int Rows { get; private set; }
        public int Columns { get; private set; }
        public List<Seat> Seats { get; private set; } = new();
        public bool IsActive { get; private set; }

        public Movie(string name, int rows, int columns)
        {
            MovieId = Guid.NewGuid();
            Name = name;
            Rows = rows;
            Columns = columns;
            IsActive = true;

            InitializeSeats();
        }

        private void InitializeSeats()
        {
            Seats.Clear();
            for (int r = 0; r < Rows; r++)
            {
                char rowChar = (char)('A' + r);
                for (int c = 1; c <= Columns; c++)
                {
                    Seats.Add(new Seat(MovieId, rowChar, c));
                }
            }
        }

        public List<Seat> GetAvailableSeats()
        {
            return Seats.Where(s => s.IsAvailable()).ToList();
        }
    
}

}
