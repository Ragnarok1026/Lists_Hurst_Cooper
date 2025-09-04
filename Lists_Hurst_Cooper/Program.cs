namespace Lists_Hurst_Cooper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Lists in C# Example
            List<string> games = new List<string>
            {
                // Initializing a list with some games
                "The Legend of Zelda: Breath of the Wild",
                "Super Mario Odyssey",
                "Marvel Rivale",
                "Hollow Knight",
                "Celeste",
            };
            // Array of other games to add
            string[] otherGames = new string[]
            {
                // Array of other games to add
                "Super Smash Bros: Ultimate",
                "Street Fighter 6",
            };
            // Displaying all games in the list
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }
            // Displaying the count of games in the list

            Console.WriteLine($"\nGames in list: {games.Count}");
            // Adding more games from the array to the list

            games.AddRange(otherGames);
            // Displaying the updated count of games in the list

            Console.WriteLine($"\nGames in list: {games.Count}");
            // Checking if a specific game is in the list and adding it if not

            if (games.Contains("Super Mario Odyssey"))
            {
                Console.WriteLine("\nWAHOO! Super Mario Odyssey is Here!");
            }
            else
            {
                games.Add("Super Mario Odyssey");
            }
            // Removing a game at a specific index if it exists
            int myInt = 6;
            // Check if the index is within the bounds of the list
            if (myInt < games.Count)
            {
                games.RemoveAt(myInt);
            }
            else
            {
                Console.WriteLine("\nGame not Found");
            }
            // Displaying all games in the list
            Console.WriteLine("\nAll games in list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }
            // Sorting the list of games
            games.Sort();
            // Displaying the sorted list of games
            Console.WriteLine("\nSorted games list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }
            // Copying the list to a new array and then clearing the original list
            string[] newList = new string[games.Count];
            
            games.CopyTo(newList);
            // Clearing the original list
            games.Clear();
            // Adding the copied games back to the list
            Console.WriteLine("\nNew List:");
            foreach (string game in games)
            {
                Console.Write(game);
            }
        }
    }
}
