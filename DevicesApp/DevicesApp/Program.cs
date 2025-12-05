using System; // Importerar System-namnområdet
using System.Collections.Generic; // Importerar List<T>

namespace DevicesApp
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Laptop> laptops = new List<Laptop>(); // Skapar en lista för att lagra Laptop-objekt
            List<MobilePhone> phones = new List<MobilePhone>(); // Skapar en lista för att lagra MobilePhone-objekt

            bool exit = false; // Variabel som används för att kontrollera huvudloopen

            while (!exit) // Huvudloop som körs tills exit blir true
            {
                // Skriver ut menyn
                Console.Write("Choose an option (1-5): "); // Ber användaren skriva in ett val

                Console.WriteLine("1. Add Laptop"); // Alternativ för att lägga till laptop
                Console.WriteLine("2. Add Mobile Phone"); // Alternativ för att lägga till mobiltelefon
                Console.WriteLine("3. Show All Laptops"); // Alternativ för att visa laptops
                Console.WriteLine("4. Show All Mobile Phones"); // Alternativ för att visa mobiler
                Console.WriteLine("5. Exit"); // Alternativ för att avsluta
               

                string choice = Console.ReadLine(); // Läser in användarens val

                switch (choice) // Bestämmer åtgärd beroende på val
                {
                    case "1": // Om användaren valde 1
                        AddLaptop(laptops); // Anropar metod för att lägga till laptop
                        break; // Hoppar ut ur switch
                    case "2": // Om användaren valde 2
                        AddMobilePhone(phones); // Anropar metod för att lägga till mobiltelefon
                        break; // Hoppar ut ur switch
                    case "3": // Om användaren valde 3
                        ShowLaptops(laptops); // Anropar metod för att visa laptops
                        break; // Hoppar ut ur switch
                    case "4": // Om användaren valde 4
                        ShowMobilePhones(phones); // Anropar metod för att visa mobiltelefoner
                        break; // Hoppar ut ur switch
                    case "5": // Om användaren valde 5
                        exit = true; // Sätter exit till true för att avsluta loopen
                        break; // Hoppar ut ur switch
                    default: // Om användaren skrev något annat än 1-5
                        Console.WriteLine("Invalid choice, try again."); // Meddelar om ogiltigt val
                        break; // Hoppar ut ur switch
                }
            }
        }

        // Metod för att lägga till laptop med try/catch
        static void AddLaptop(List<Laptop> laptops)
        {
            try // Försöker läsa in data
            {
                Console.Write("Enter Laptop Brand: "); // Frågar efter märke
                string brand = Console.ReadLine(); // Läser in märke

                Console.Write("Enter Model Name: "); // Frågar efter modell
                string model = Console.ReadLine(); // Läser in modell

                Console.Write("Enter Price: "); // Frågar efter pris
                decimal price = decimal.Parse(Console.ReadLine()); // Konverterar till decimal, kan ge FormatException

                Console.Write("Enter Purchase Date (yyyy-mm-dd): "); // Frågar efter datum
                DateTime date = DateTime.Parse(Console.ReadLine()); // Konverterar till DateTime, kan ge FormatException

                Console.Write("Enter RAM (GB): "); // Frågar efter RAM
                int ram = int.Parse(Console.ReadLine()); // Konverterar till int, kan ge FormatException

                Laptop laptop = new Laptop(brand, model, price, date, ram); // Skapar nytt Laptop-objekt
                laptops.Add(laptop); // Lägger till objektet i listan

                Console.WriteLine("Laptop added successfully!"); // Meddelar användaren
            }
            catch (FormatException) // Fångar felaktig inmatning
            {
                Console.WriteLine("Invalid input. Please enter numbers correctly (Price, Date, RAM).");
            }
            catch (Exception ex) // Fångar andra fel
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        // Metod för att lägga till mobiltelefon med try/catch
        static void AddMobilePhone(List<MobilePhone> phones)
        {
            try
            {
                Console.Write("Enter Phone Brand: "); // Frågar efter märke
                string brand = Console.ReadLine(); // Läser in märke

                Console.Write("Enter Model Name: "); // Frågar efter modell
                string model = Console.ReadLine(); // Läser in modell

                Console.Write("Enter Price: "); // Frågar efter pris
                decimal price = decimal.Parse(Console.ReadLine()); // Konverterar till decimal

                Console.Write("Enter Purchase Date (yyyy-mm-dd): "); // Frågar efter datum
                DateTime date = DateTime.Parse(Console.ReadLine()); // Konverterar till DateTime

                Console.Write("Enter Operating System: "); // Frågar efter OS
                string os = Console.ReadLine(); // Läser in OS

                MobilePhone phone = new MobilePhone(brand, model, price, date, os); // Skapar nytt MobilePhone-objekt
                phones.Add(phone); // Lägger till i listan

                Console.WriteLine("Mobile phone added successfully!"); // Meddelar användaren
            }
            catch (FormatException) // Fångar felaktig inmatning
            {
                Console.WriteLine("Invalid input. Please enter numbers correctly (Price, Date).");
            }
            catch (Exception ex) // Fångar andra fel
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        // Metod för att visa alla laptops med foreach
        static void ShowLaptops(List<Laptop> laptops)
        {
            if (laptops.Count == 0) // Om listan är tom
            {
                Console.WriteLine("No laptops available."); // Meddelar användaren
                return; // Avslutar metoden
            }

            Console.WriteLine("\n=== Laptop List ==="); // Rubrik
            foreach (Laptop laptop in laptops) // Loopar igenom alla laptops
            {
                laptop.DisplayInfo(); // Visar info om varje laptop
            }
        }

        // Metod för att visa alla mobiltelefoner med foreach
        static void ShowMobilePhones(List<MobilePhone> phones)
        {
            if (phones.Count == 0) // Om listan är tom
            {
                Console.WriteLine("No mobile phones available."); // Meddelar användaren
                return; // Avslutar metoden
            }

            Console.WriteLine("\n=== Mobile Phone List ==="); // Rubrik
            foreach (MobilePhone phone in phones) // Loopar igenom alla mobiltelefoner
            {
                phone.DisplayInfo(); // Visar info om varje telefon
            }
        }
    }
}
