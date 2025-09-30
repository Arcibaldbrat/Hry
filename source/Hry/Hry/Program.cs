using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Random rnd = new Random();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; // háčky, čárky

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════════");
            Console.WriteLine("          🎮 HERNÍ MENU 🎮");
            Console.WriteLine("═══════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine("1️⃣  Piškvorky (3x3)");
            Console.WriteLine("2️⃣  Kámen – Nůžky – Papír");
            Console.WriteLine("3️⃣  Hangman");
            Console.WriteLine("4️⃣  Konec");

            Console.Write("\nVyber hru (1-4): ");
            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1": TicTacToe(); break;
                case "2": RockPaperScissors(); break;
                case "3": Hangman(); break;
                case "4": return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠ Neplatná volba!");
                    Console.ResetColor();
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
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== PIŠKVORKY ===\n");
            Console.ResetColor();

            PrintBoard(board);

            Console.WriteLine($"\n👉 Hráč {currentPlayer}, zadej řádek a sloupec (0-2): ");
            string[] input = (Console.ReadLine() ?? "").Split();
            if (input.Length != 2) continue;

            if (int.TryParse(input[0], out int r) && int.TryParse(input[1], out int c))
            {
                if (r >= 0 && r < 3 && c >= 0 && c < 3 && board[r, c] == ' ')
                {
                    board[r, c] = currentPlayer;
                    moves++;

                    if (CheckWin(board, currentPlayer))
                    {
                        Console.Clear();
                        PrintBoard(board);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n🎉 Hráč {currentPlayer} vyhrál!");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }
                    else if (moves == 9)
                    {
                        Console.Clear();
                        PrintBoard(board);
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("\n🤝 Remíza!");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }

                    currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                }
            }
        }
    }

    static void PrintBoard(char[,] b)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("   0   1   2");
        Console.ResetColor();

        for (int i = 0; i < 3; i++)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(i + " ");
            Console.ResetColor();

            for (int j = 0; j < 3; j++)
            {
                if (b[i, j] == 'X') Console.ForegroundColor = ConsoleColor.Green;
                else if (b[i, j] == 'O') Console.ForegroundColor = ConsoleColor.Red;

                Console.Write(" " + b[i, j] + " ");
                Console.ResetColor();

                if (j < 2) Console.Write("|");
            }
            Console.WriteLine();
            if (i < 2) Console.WriteLine("  ---+---+---");
        }
    }

    static bool CheckWin(char[,] b, char p)
    {
        for (int i = 0; i < 3; i++)
            if ((b[i, 0] == p && b[i, 1] == p && b[i, 2] == p) ||
                (b[0, i] == p && b[1, i] == p && b[2, i] == p))
                return true;

        if ((b[0, 0] == p && b[1, 1] == p && b[2, 2] == p) ||
            (b[0, 2] == p && b[1, 1] == p && b[2, 0] == p))
            return true;

        return false;
    }

    // ---------------- KÁMEN NŮŽKY PAPÍR ----------------
    static void RockPaperScissors()
    {
        string[] options = { "kámen", "nůžky", "papír" };

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== KÁMEN – NŮŽKY – PAPÍR ===\n");
        Console.ResetColor();

        Console.Write("Zadej svůj tah (kámen/nůžky/papír): ");
        string player = Console.ReadLine()?.ToLower();

        if (!options.Contains(player))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⚠ Neplatný tah!");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        string computer = options[rnd.Next(options.Length)];
        Console.WriteLine($"💻 Počítač hraje: {computer}");

        if (player == computer)
            Console.WriteLine("🤝 Remíza!");
        else if ((player == "kámen" && computer == "nůžky") ||
                 (player == "nůžky" && computer == "papír") ||
                 (player == "papír" && computer == "kámen"))
            Console.WriteLine("🎉 Vyhrál jsi!");
        else
            Console.WriteLine("😢 Prohrál jsi!");

        Console.ReadKey();
    }

    // ---------------- HANGMAN ----------------
    static void Hangman()
    {
        string[] words = { "programovani", "csharp", "pocitac", "herni", "hangman", "algoritmus", "knihovna" };
        string word = words[rnd.Next(words.Length)];

        HashSet<char> guessed = new HashSet<char>();
        HashSet<char> wrongGuesses = new HashSet<char>();
        int lives = 6;

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== HANGMAN ===\n");
            Console.ResetColor();

            DrawHangman(lives);

            string display = string.Join(" ", word.Select(c => guessed.Contains(c) ? c : '_'));
            Console.WriteLine("\nSlovo: " + display);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Špatné pokusy: " + (wrongGuesses.Count == 0 ? "-" : string.Join(", ", wrongGuesses)));
            Console.ResetColor();

            Console.WriteLine($"Životy: {lives}");

            if (word.All(c => guessed.Contains(c)))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🎉 Gratuluju, vyhrál jsi! Slovo bylo: {word}");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (lives <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n😢 Prohrál jsi! Slovo bylo: {word}");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("\nZadej písmeno: ");
            string input = Console.ReadLine()?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(input) || input.Length != 1 || !char.IsLetter(input[0]))
                continue;

            char guess = input[0];

            if (guessed.Contains(guess) || wrongGuesses.Contains(guess))
                continue;

            if (word.Contains(guess))
                guessed.Add(guess);
            else
            {
                wrongGuesses.Add(guess);
                lives--;
            }
        }
    }

    static void DrawHangman(int lives)
    {
        string[] stages = {
@"
  +---+
  |   |
  O   |
 /|\  |
 / \  |
      |
=========",
@"
  +---+
  |   |
  O   |
 /|\  |
 /    |
      |
=========",
@"
  +---+
  |   |
  O   |
 /|\  |
      |
      |
=========",
@"
  +---+
  |   |
  O   |
 /|   |
      |
      |
=========",
@"
  +---+
  |   |
  O   |
  |   |
      |
      |
=========",
@"
  +---+
  |   |
  O   |
      |
      |
      |
=========",
@"
  +---+
  |   |
      |
      |
      |
      |
========="
        };

        Console.WriteLine(stages[6 - lives]);
    }
}
