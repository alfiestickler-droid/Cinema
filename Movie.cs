using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class Movie
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int DurationMins { get; set; }
        public string AgeRating { get; set; } = string.Empty;

        public Movie() { }

        public Movie(string title, string genre, int durationMins, string ageRating)
        {
            Title = title;
            Genre = genre;
            DurationMins = durationMins;
            AgeRating = ageRating;
        }

        public override string ToString()
        {
            return $"Title: {Title} | Genre: {Genre} | Duration: {DurationMins} mins | Age Rating: {AgeRating}";
        }
    }
}
