using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using MovieApp.Models;
using Newtonsoft.Json;

namespace MovieApp.Services
{
    sealed class MovieManager

    {

        public static string path = "C:\\Users\\user\\source\\repos\\New beginning\\Movie project\\ConsoleApp1\\Data\\movie.json";
        public static void Add(List<Movie> movies)
        {
            try
            {
                var json = JsonConvert.SerializeObject(movies, Formatting.Indented);
                using (StreamWriter sw = new StreamWriter(path))
                {
                    sw.WriteLine(json);
                }
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        public static List<Movie> Show()
        {
            try
            {
                string result;
                using (StreamReader sr = new StreamReader(path))
                {
                    result = sr.ReadToEnd();
                }
                List<Movie> movies = JsonConvert.DeserializeObject<List<Movie>>(result);
                return movies;
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;

            }

        }
    }
}
