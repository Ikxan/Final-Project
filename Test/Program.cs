/*
 * Author: Ikxan Yander Correa Remigio
 * Date: 10/12/2026
 * Description: Console Top 10 Score Board using parallel arrays.
 */

using System;

namespace TopTenArcadeBoard
{
    internal class Program
    {
        private const int BoardCapacity = 10;
        private const int MinNameLength = 1;
        private const int MaxNameLength = 16;
        private const int MinPoints = 0;
        private const int MaxPoints = 9999;

        private static void Main(string[] args)
        {
            string[] playerNames =
            {
                "Palermo",
                "Rivera",
                "Macho",
                "Ikxan",
                "Ian",
                "Eduardo",
                "Sebastian",
                "Sergio",
                "Jaziel",
                "Esteban"
            };

            int[] playerScores =
            {
                9457,
                8000,
                6780,
                6200,
                6100,
                5042,
                3535,
                1030,
                398,
                87

            };

            Console.Clear();
            Console.WriteLine("Welcome to the Top 10 Score Board!");
            Console.Write("Enter your name: ");
            string visitorName = PromptForName();

            bool activeSession = true;
            while (activeSession)
            {
                RenderScoreBoard(playerNames, playerScores, visitorName);

                string command = PromptForCommand();
                if (command == "X")
                {
                    activeSession = false;
                    Console.WriteLine($"Thanks for visiting, {visitorName}! See you again!");
                    continue;
                }

                Console.Write("Username: ");
                string entryName = PromptForName();
                int entryScore = PromptForScore();

                bool placed = TryPlaceScore(playerNames, playerScores, entryName, entryScore);
                if (!placed)
                {
                    Console.WriteLine("That score didn't make the Top 10. Press any key to continue. . .");
                    Console.ReadKey(intercept: true);
                }
            }
           
        }

        private static void RenderScoreBoard(string[] playerNames, int[] playerScores, string visitorName)
        {
            Console.Clear();
            Console.WriteLine($"Welcome to " +
                $"the Top 10 Score Board, {visitorName}!");
            Console.WriteLine();

            for (int idx = 0; idx < BoardCapacity; idx++)
            {
                Console.WriteLine("{0, -16} {1, 4}", playerNames[idx], playerScores[idx]);
                Console.WriteLine();
            }
        }

        private static string PromptForCommand()
        {
            while (true)
            {
                Console.Write("Enter [N] New Score or [X] Exit: ");
                string? raw = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (raw == "N" || raw == "X")
                {
                    return raw;
                }

                Console.Write("Please enter 'N' to add score or 'X' to quit.");
            }
        }

        private static string PromptForName()
        {
            while (true)
            {
                string? raw = Console.ReadLine();

                if (!string.IsNullOrEmpty(raw) &&
                    raw.Length >= MinNameLength &&
                    raw.Length <= MaxNameLength)
                {
                    return raw;
                }

                Console.Write($"Invalid name. Must be {MinNameLength} to {MaxNameLength} characters. Try again: ");
            }
        }

        private static int PromptForScore()
        {
            while (true)
            {
                Console.Write("Score: ");
                string? raw = Console.ReadLine()?.Trim();

                if (int.TryParse(raw, out int value) &&
                    value >= MinPoints &&
                    value <= MaxPoints)
                {
                    return value;
                }

                Console.WriteLine($"Invalid score. Enter a whole number from {MinPoints} to {MaxPoints}");
            }
        }

        private static bool TryPlaceScore(string[] playerNames, int[] playerScores, string candidateName, int candidateScore)
        {
            int targetRank = -1;

            for (int idx = BoardCapacity - 1; idx >= 0; idx--)
            {
                if (candidateScore > playerScores[idx])
                {
                    targetRank = idx;
                }
                else
                {
                    break;
                }
            }

            if (targetRank == -1)
            {
                return false;
            }

            for (int idx = BoardCapacity - 1; idx > targetRank; idx--)
            {
                playerNames[idx] = playerNames[idx - 1];
                playerScores[idx] = playerScores[idx - 1];
            }

            playerNames[targetRank] = candidateName;
            playerScores[targetRank] = candidateScore;
            return true;
        }
        
    }
}