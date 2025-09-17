using System;
using System.Collections.Generic;

namespace whileloops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NewGuildList();
        }

        static void NewGuildList()
        {
            // Start with an empty List<string> for the guild roster
            List<string> guildRoster = new List<string>();
            string userChoice = "";

            Console.WriteLine("=== Guild Roster Builder ===");
            Console.WriteLine("Welcome, Guild Master!");

            // Use a do/while loop to prompt at least once
            do
            {
                // Prompt for character name
                Console.WriteLine("\nEnter a character name for your guild:");
                string characterName = Console.ReadLine();

                // Handle blank input gracefully
                if (string.IsNullOrWhiteSpace(characterName))
                {
                    Console.WriteLine("Please enter a valid character name (cannot be blank).");
                    continue; // Re-prompt without adding anything
                }

                // Add the valid name to the roster
                guildRoster.Add(characterName.Trim());
                Console.WriteLine($"'{characterName.Trim()}' has been added to your guild!");

                // Clear the console after each entry
                Console.Clear();
                
                Console.WriteLine("=== Guild Roster Builder ===");
                Console.WriteLine($"Current guild size: {guildRoster.Count} member(s)");

                // Prompt to add another or finish
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("A - Add another character");
                Console.WriteLine("F - Finish and display final roster");
                Console.Write("Enter your choice (A/F): ");
                
                userChoice = Console.ReadLine();
                
                // Normalize input (trim and lowercase)
                if (!string.IsNullOrWhiteSpace(userChoice))
                {
                    userChoice = userChoice.Trim().ToLower();
                }

            } while (userChoice != "f");

            // Display final roster in clean, numbered format
            Console.Clear();
            Console.WriteLine("=== FINAL GUILD ROSTER ===");
            
            if (guildRoster.Count > 0)
            {
                for (int i = 0; i < guildRoster.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {guildRoster[i]}");
                }
                Console.WriteLine($"\nTotal members: {guildRoster.Count}");
            }
            else
            {
                Console.WriteLine("No members in the guild roster.");
            }

            Console.WriteLine("\nThank you for using Guild Roster Builder!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

