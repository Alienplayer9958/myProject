using System;
using System.Collections.Generic;

namespace myProject
{
    class myGames
    {
        static void Main(string[] args)
        {
            HashSet<int> usedGameIds = new HashSet<int>();

            //Game 1
            Game game1 = new Game();
            game1.SetTrans();
            game1.SetId(1);
            game1.SetTitle("Minecraft");
            game1.SetGenre("Sandbox");
            usedGameIds.Add(1); 

            //Game 2
            Game game2 = new Game();
            game2.SetTrans();
            Console.WriteLine("Enter Game ID:");
            game2.SetId(GetUniqueGameId(usedGameIds)); 
            Console.WriteLine("Enter Game Title:");
            game2.SetTitle(Console.ReadLine());
            Console.WriteLine("Enter Game Genre:");
            game2.SetGenre(Console.ReadLine());

            //Game 3
            Game game3 = new Game(3, "Skyrim", "RPG");
            game3.SetTrans();
            usedGameIds.Add(3);

            //Game 4
            Console.WriteLine("Enter Game ID:");
            int tempId = GetUniqueGameId(usedGameIds); 
            Console.WriteLine("Enter Game Title:");
            string tempTitle = Console.ReadLine();
            Console.WriteLine("Enter Game Genre:");
            string tempGenre = Console.ReadLine();
            Game game4 = new Game(tempId, tempTitle, tempGenre);
            game4.SetTrans();

            Console.WriteLine($"-_-_-_-_-Total number of transactions: {game1.GetTrans()}-_-_-_-_-");

            displayGames(game1);
            Console.WriteLine();
            displayGames(game2);
            Console.WriteLine();
            displayGames(game3);
            Console.WriteLine();
            displayGames(game4);
            Console.WriteLine();
        }

        static void displayGames(Game g)
        {
            Console.WriteLine("-_-_-_-_-_-_-_-_-_-Game Information-_-_-_-_-_-_-_-_-_-");
            Console.WriteLine($"ID: {g.GetId()}");
            Console.WriteLine($"Title: {g.GetTitle()}");
            Console.WriteLine($"Genre: {g.GetGenre()}");
        }

        
        static int GetUniqueGameId(HashSet<int> usedGameIds)
        {
            while (true)
            {
                try
                {
                    int id = int.Parse(Console.ReadLine());

                    if (usedGameIds.Contains(id))
                    {
                        throw new Exception("This Game ID already exists. Please try again.");
                    }

                    usedGameIds.Add(id);
                    return id;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a numeric Game ID:");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

    }
    class Game
    {
        private int _id;
        private string _title;
        private string _genre;
        public Game()
        { _id = 0; _title = ""; _genre = ""; }
        public Game(int i, string title, string genre)
        { _id = i; _title = title; _genre = genre; }
        public void SetId(int id)
        { _id = id; }
        public int GetId()
        { return _id; }
        public void SetTitle(string title)
        { _title = title; }
        public string GetTitle()
        { return _title; }
        public void SetGenre(string genre)
        { _genre = genre; }
        public string GetGenre()
        { return _genre; }

        private static int _transactions = 0;
        public void SetTrans() { _transactions++; }
        public int GetTrans() { return _transactions; }
    }
}