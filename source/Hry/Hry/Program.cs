using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Sdílený Random, aby se neopakovaly náhodné hodnoty při rychlém volání
    static Random rnd = new Random();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Herní menu ===");
            Console.WriteLine("1. Piškvorky (3x3)");
            Console.WriteLine("2. Kámen, nůžky, papír");
            Console.WriteLine("3. Hangman");
            Console.WriteLine("4. Konec");
            Console.Write("Vyber hru (1-4): ");
            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    TicTacToe();
                    break;
                case "2":
                    RockPaperScissors();
                    break;
                case "3":
                    Hangman();
                    break;
                case "4":
                    Console.WriteLine("Ahoj! Díky za hraní.");
                    return;
                default:
                    Console.WriteLine("Neplatná volba. Stiskni libovolnou klávesu a zkus to znovu.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // ---------------- PIŠKVORKY ----------------
    static void TicTacToe()
    {
        char[,] board = new char[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                board[i, j] = ' ';

        char currentPlayer = 'X';
        int moves = 0;

        while (true)
        {
            Console.Clear();
            PrintBoard(board);

            Console.WriteLine($"Hráč {currentPlayer}, zadej řádek a sloupec (0-2, oddělené mezerou): ");
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] input = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (input.Length != 2)
            {
                Console.WriteLine("Neplatný vstup. Zadej dvě čísla oddělená mezerou (např. 0 2).");
                Console.ReadKey();
                continue;
            }

            if (!int.TryParse(input[0], out int r) || !int.TryParse(input[1], out int c))
            {
                Console.WriteLine("Řádek a sloupec musí být čísla (0-2).");
                Console.ReadKey();
                continue;
            }

            if (r < 0 || r > 2 || c < 0 || c > 2)
            {
                Console.WriteLine("Indexy jsou mimo rozsah (0-2).");
                Console.ReadKey();
                continue;
            }

            if (board[r, c] != ' ')
            {
                Console.WriteLine("Pole je již obsazené. Zkus jinou pozici.");
                Console.ReadKey();
                continue;
            }

            board[r, c] = currentPlayer;
            moves++;

            if (CheckWin(board, currentPlayer))
            {
                Console.Clear();
                PrintBoard(board);
                Console.WriteLine($"Hráč {currentPlayer} vyhrál!");
                Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
                Console.ReadKey();
                return;
            }
            else if (moves == 9)
            {
                Console.Clear();
                PrintBoard(board);
                Console.WriteLine("Remíza!");
                Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
                Console.ReadKey();
                return;
            }

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
        }
    }

    static void PrintBoard(char[,] b)
    {
        Console.WriteLine();
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($" {b[i, 0]} | {b[i, 1]} | {b[i, 2]} ");
            if (i < 2) Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
    }

    static bool CheckWin(char[,] b, char p)
    {
        for (int i = 0; i < 3; i++)
        {
            if (b[i, 0] == p && b[i, 1] == p && b[i, 2] == p) return true; // řádky
            if (b[0, i] == p && b[1, i] == p && b[2, i] == p) return true; // sloupce
        }

        if (b[0, 0] == p && b[1, 1] == p && b[2, 2] == p) return true; // diagonála
        if (b[0, 2] == p && b[1, 1] == p && b[2, 0] == p) return true; // druhá diagonála

        return false;
    }

    // ---------------- KÁMEN NŮŽKY PAPÍR ----------------
    static void RockPaperScissors()
    {
        string[] options = { "kámen", "nůžky", "papír" };

        Console.Clear();
        Console.Write("Zadej svůj tah (kámen/nůžky/papír): ");
        string playerRaw = Console.ReadLine()?.Trim().ToLower() ?? "";

        // akceptuj krátké tvary také: k, n, p
        string player = playerRaw switch
        {
            "k" => "kámen",
            "n" => "nůžky",
            "p" => "papír",
            _ => playerRaw
        };

        if (!options.Contains(player))
        {
            Console.WriteLine("Neplatný tah. Použij 'kámen', 'nůžky' nebo 'papír' (nebo zkratky k/n/p).");
            Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
            Console.ReadKey();
            return;
        }

        string computer = options[rnd.Next(options.Length)];
        Console.WriteLine($"Počítač hraje: {computer}");

        if (player == computer)
            Console.WriteLine("Remíza!");
        else if ((player == "kámen" && computer == "nůžky") ||
                 (player == "nůžky" && computer == "papír") ||
                 (player == "papír" && computer == "kámen"))
            Console.WriteLine("Vyhrál jsi!");
        else
            Console.WriteLine("Prohrál jsi!");

        Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
        Console.ReadKey();
    }

    // ---------------- HANGMAN ----------------
    static void Hangman()
    {
        string[] words = { "programovani", "csharp", "pocitac", "herni", "hangman", "algoritmus", "knihovna" };
        string word = words[rnd.Next(words.Length)];
        HashSet<char> guessed = new HashSet<char>();
        int lives = 6;

        while (true)
        {
            Console.Clear();

            // Sestav výpis slova podle uhodnutých písmen
            string display = string.Join(" ", word.Select(ch => guessed.Contains(ch) ? ch.ToString() : "_"));
            Console.WriteLine("Hangman");
            Console.WriteLine("Slovo: " + display);
            Console.WriteLine($"Životy: {lives}");
            Console.WriteLine("Tipnutá písmena: " + (guessed.Count == 0 ? "-" : string.Join(", ", guessed)));
            Console.Write("Zadej písmeno (nebo napiš '!' pro ukončení): ");
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";

            if (string.IsNullOrEmpty(input))
                continue;

            if (input == "!")
            {
                Console.WriteLine($"Ukončeno. Slovo bylo: {word}");
                Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
                Console.ReadKey();
                return;
            }

            if (input.Length != 1 || !char.IsLetter(input[0]))
            {
                Console.WriteLine("Zadej prosím právě jedno písmeno (a-z).");
                Console.ReadKey();
                continue;
            }

            char guess = input[0];

            if (guessed.Contains(guess))
            {
                Console.WriteLine("Toto písmeno jsi už tipnul. Zkus jiné.");
                Console.ReadKey();
                continue;
            }

            // Přidej do tipnutých písmen
            guessed.Add(guess);

            if (!word.Contains(guess))
            {
                lives--;
                Console.WriteLine($"Špatně! Ztrácíš život. Zbylé životy: {lives}");
            }
            else
            {
                Console.WriteLine("Správně!");
            }

            // Zkontroluj, zda jsou všechna písmena odhalena
            bool allGuessed = word.All(ch => guessed.Contains(ch));
            if (allGuessed)
            {
                Console.WriteLine($"Gratuluji! Uhodl jsi slovo: {word}");
                Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
                Console.ReadKey();
                return;
            }

            if (lives <= 0)
            {
                Console.WriteLine($"Prohrál jsi! Slovo bylo: {word}");
                Console.WriteLine("Stiskni libovolnou klávesu pro návrat do menu.");
                Console.ReadKey();
                return;
            }

            // Malá pauza před dalším kolem
            Console.WriteLine("Pokračuj dalším tahem...");
            Console.ReadKey();
        }
    }
}

