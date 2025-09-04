namespace Lists_Hurst_Cooper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> games = new List<string>
            {
                "The Legend of Zelda: Breath of the Wild",
                "Super Mario Odyssey",
                "Marvel Rivale",
                "Hollow Knight",
                "Celeste",
            };

            string[] otherGames = new string[]
            {
                "Super Smash Bros: Ultimate",
                "Street Fighter 6",
            };

            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            Console.WriteLine($"\nGames in list: {games.Count}");

            games.AddRange(otherGames);

            Console.WriteLine($"\nGames in list: {games.Count}");

            if (games.Contains("Super Mario Odyssey"))
            {
                Console.WriteLine("\nWAHOO! Super Mario Odyssey is Here!");
            }
            else
            {
                games.Add("Super Mario Odyssey");
            }

            int myInt = 6;

            if (myInt < games.Count)
            {
                games.RemoveAt(myInt);
            }
            else
            {
                Console.WriteLine("\nGame not Found");
            }

            Console.WriteLine("\nAll games in list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            games.Sort();

            Console.WriteLine("\nSorted games list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            string[] newList = new string[games.Count];

            games.CopyTo(newList);

            games.Clear();

            Console.WriteLine("\nNew List:");
            foreach (string game in games)
            {
                Console.Write(game);
            }
        }
    }
}
