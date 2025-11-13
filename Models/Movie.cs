using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieApp.Interfaces;
using MovieApp.Models;

namespace MovieApp.Models
{
    internal class Movie : Media, IPlayable
    {
        public Genre Genre { get; set; }
        public bool MarkAsWatched {  get; set; }

        public Movie(int Id, string Title, string Author, int Year, Genre Genre, bool MarkAsWatched)
        {
            this.Id = Id;
            this.Title = Title;
            this.Author = Author;
            this.Year = Year;
            this.Genre = Genre;
            this.MarkAsWatched = MarkAsWatched;

        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"{Author}|{Title}|{Genre}|{MarkAsWatched}"); 
        }


        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped");
        }

        public void MarkAsWatchedMovie()
        {
            MarkAsWatched = true;
            UpdateMovieJson();
        }

        public void MarkAsUnwatchedMovie()
        {
            MarkAsWatched = false;
            UpdateMovieJson();
        }

        private void UpdateMovieJson()
        {
            var movies = MovieApp.Services.MovieManager.Show();

            var movieToUpdate = movies.FirstOrDefault(m => m.Title == this.Title);
            if (movieToUpdate != null)
            {
                movieToUpdate.MarkAsWatched = this.MarkAsWatched;
            }

            MovieApp.Services.MovieManager.Add(movies);
        }
    }


}

