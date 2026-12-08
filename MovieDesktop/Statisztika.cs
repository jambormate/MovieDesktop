using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();

        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nem sikerült kapcsolódni az adatbázishoz...");
                Console.WriteLine(ex.Message);
                Environment.Exit(1);
            }
            AtlagErtekeles();
            LegmagasabbErtekeles();
            KetezerutaniFilmek();
            Mufaj();
        }
        private static void AtlagErtekeles()
        {
            double atlag = movies.Average(m => m.Rating);
            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }

        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).First();
            Console.WriteLine($"A legmagasabb értékelésű film:");
            Console.WriteLine($"Cím: {film.Title}");
            Console.WriteLine($"Megjelenés éve: {film.Year}");
            Console.WriteLine($"Értékelés: {film.Rating}");
        }

        private static void KetezerutaniFilmek()
        {
            int ketezerutan = movies.Count(m => m.Year > 2000);
            Console.WriteLine($"2000 után megjelent filmek száma: {ketezerutan}");
        }

        private static void Mufaj()
        {
            Console.Write("Add meg a keresett műfajt: ");
            string mufaj = Console.ReadLine();

            var talalatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m=>m.Year).ToList();

            if (talalatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen műfajú film");
            }
            else
            {
                foreach (var item in talalatok)
                {
                    Console.WriteLine($"{item.Title} - {item.Year} - {item.Rating}");
                }
            }
        }
    }
}
