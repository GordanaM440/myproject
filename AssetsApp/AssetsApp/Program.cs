using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AssetsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Device> assets = new List<Device>(); // Lista för alla assets
            bool exit = false;                         // Kontroll för huvudloop

            // Huvudloop
            while (!exit)
            {
                // Skriver ut meny
                Console.WriteLine("\n1. Add Computer");
                Console.WriteLine("2. Add Phone");
                Console.WriteLine("3. Show Sorted List");
                Console.WriteLine("4. Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine(); // Läs användarens val

                switch (choice)
                {
                    case "1": // Lägg till dator
                        assets.Add(CreateComputer()); // Anropar metod och lägger till i listan
                        break;
                    case "2": // Lägg till telefon
                        assets.Add(CreatePhone());    // Anropar metod och lägger till i listan
                        break;
                    case "3": // Visa sorterad lista
                        ShowSortedAssets(assets);    // Anropar metod
                        break;
                    case "4": // Avsluta
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice"); // Ogiltigt val
                        break;
                }
            }
        }

        // Skapar dator med try/catch för säker inmatning
        static Computer CreateComputer()
        {
            string brand = "";
            string model = "";
            decimal price = 0;
            DateTime date = DateTime.Now;
            int ram = 0;

            Console.Write("Brand: ");
            brand = Console.ReadLine(); // Läs in märke

            Console.Write("Model: ");
            model = Console.ReadLine(); // Läs in modell

            // Try/catch-loop för pris
            while (true)
            {
                try
                {
                    Console.Write("Price: ");
                    price = decimal.Parse(Console.ReadLine()); // Konvertera till decimal
                    break; // Avsluta loop vid korrekt input
                }
                catch (FormatException) // Om fel format
                {
                    Console.WriteLine("Invalid input. Enter a number for price.");
                }
            }

            // Try/catch-loop för datum
            while (true)
            {
                try
                {
                    Console.Write("Purchase Date (yyyy-mm-dd): ");
                    date = DateTime.Parse(Console.ReadLine()); // Konvertera till DateTime
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format.");
                }
            }

            // Try/catch-loop för RAM
            while (true)
            {
                try
                {
                    Console.Write("RAM (GB): ");
                    ram = int.Parse(Console.ReadLine()); // Konvertera till int
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Enter a number for RAM.");
                }
            }

            return new Computer(brand, model, price, date, ram); // Skapa objekt
        }

        // Skapar telefon med try/catch för säker inmatning
        static Phone CreatePhone()
        {
            string brand = "";
            string model = "";
            string os = "";
            decimal price = 0;
            DateTime date = DateTime.Now;

            Console.Write("Brand: ");
            brand = Console.ReadLine(); // Läs in märke

            Console.Write("Model: ");
            model = Console.ReadLine(); // Läs in modell

            Console.Write("OS: ");
            os = Console.ReadLine(); // Läs in operativsystem

            // Try/catch-loop för pris
            while (true)
            {
                try
                {
                    Console.Write("Price: ");
                    price = decimal.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Enter a number for price.");
                }
            }

            // Try/catch-loop för datum
            while (true)
            {
                try
                {
                    Console.Write("Purchase Date (yyyy-mm-dd): ");
                    date = DateTime.Parse(Console.ReadLine());
                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format.");
                }
            }

            return new Phone(brand, model, price, date, os); // Skapa objekt
        }

        // Visar sorterad lista med foreach
        static void ShowSortedAssets(List<Device> assets)
        {
            if (assets.Count == 0)
            {
                Console.WriteLine("No assets to display.");
                return;
            }

            // Sortera: Computers först, Phones efter, sedan datum
            var sorted = assets
                .OrderBy(d => d is Phone) // Computers = false, Phones = true
                .ThenBy(d => d.PurchaseDate); // Sortera efter datum

            Console.WriteLine("\n=== Sorted Asset List ===");

            // Loop med foreach för att visa alla objekt
            foreach (var asset in sorted)
            {
                DateTime threeYears = asset.PurchaseDate.AddYears(3); // 3 år från köpedatum
                DateTime threeMonthsBefore = threeYears.AddMonths(-3); // 3 månader innan 3 år

                // Om köpet är nära 3 år markera rött
                if (DateTime.Now >= threeMonthsBefore && DateTime.Now < threeYears)
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ResetColor();

                asset.DisplayInfo(); // Visa information
                Console.ResetColor(); // Återställ färg
            }
        }
    }
}
