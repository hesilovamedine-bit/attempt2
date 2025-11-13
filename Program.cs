namespace MovieApp.Models;
using System;
using MovieApp.Models;
using MovieApp.Services;

    internal class Program
    {
        static void Main(string[] args) { 
            
        
         
        
        //Movie movie = new Movie(1, "Shutter Island", "Martin Scorsese", 2010,Genre.Drama,false);
        //Movie movie_2 = new Movie(1, "Killers of the Flower Moon", "Martin Scorsese", 2023, Genre.Drama, false);
        //Movie movie_3 = new Movie(1, "Kindom Of Heaven", "Ridley Scott", 2005, Genre.Action, false);

        List<Movie> movies = MovieManager.Show();

        //yeni kitabi liste elave edirik
        movies.Add(new Movie(1, "Annabelle", "John R. Leonetti", 2014, Genre.Horror, false));
        movies.ForEach(movie => movie.DisplayInfo());
        //yenilenmis listi jsona yazdiririq
        MovieManager.Add(movies);
        //Console.WriteLine(MovieManager.Show());

    }
}

