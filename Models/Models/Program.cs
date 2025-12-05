using OfficeInventory.Models;
using System;
using System.Collections.Generic;


namespace OfficeInventory
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Skapar listan med enheter
                List<Device> items = new List<Device>()
                {
                    new Device { Type="Phone",    Brand="iPhone",  Model="8",         Office="Spain",  PurchaseDate=DateTime.Parse("12/29/2018"), PriceUSD=970 },
                    new Device { Type="Computer", Brand="HP",      Model="Elitebook", Office="Spain",  PurchaseDate=DateTime.Parse("6/1/2019"),   PriceUSD=1423 },
                    new Device { Type="Phone",    Brand="iPhone",  Model="11",        Office="Spain",  PurchaseDate=DateTime.Parse("9/25/2020"),  PriceUSD=990 },
                    new Device { Type="Phone",    Brand="iPhone",  Model="X",         Office="Sweden", PurchaseDate=DateTime.Parse("7/15/2018"),  PriceUSD=1245 },
                    new Device { Type="Computer", Brand="Motorola",Model="Razr",      Office="Sweden", PurchaseDate=DateTime.Parse("3/16/2020"),  PriceUSD=970 },
                    new Device { Type="Computer", Brand="HP",      Model="Elitebook", Office="Sweden", PurchaseDate=DateTime.Parse("4/21/2017"),  PriceUSD=588 },
                    new Device { Type="Computer", Brand="Asus",    Model="W234",      Office="USA",    PurchaseDate=DateTime.Parse("5/28/2018"),  PriceUSD=1299 },
                    new Device { Type="Computer", Brand="Lenovo",  Model="Yoga 730",  Office="USA",    PurchaseDate=DateTime.Parse("5/21/2019"),  PriceUSD=835 },
                    new Device { Type="Computer", Brand="Lenovo",  Model="Yoga 530",  Office="USA",    PurchaseDate=DateTime.Parse("5/21/2019"),  PriceUSD=1030 },
                };

                // Skapar serviceklassen
                DeviceService service = new DeviceService();

                // Konvertera valutor
                service.ConvertCurrencies(items);

                // Sortera listan
                var sorted = service.Sort(items);

                // Skriv ut tabell
                service.PrintTable(sorted);
            }
            catch (Exception ex)
            {
                // Fångar fel i huvudprogrammet
                Console.WriteLine($"Ett oväntat fel uppstod: {ex.Message}");
            }

            Console.ReadLine(); // Håller konsolen öppen
        }
    }
}

