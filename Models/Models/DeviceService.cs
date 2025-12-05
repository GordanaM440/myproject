using System;
using System.Collections.Generic;
using System.Text;


namespace OfficeInventory.Models
{
    public class DeviceService
    {
        // Konverterar alla valutor i listan
        public void ConvertCurrencies(List<Device> items)
        {
            try
            {
                foreach (var d in items)                 // Loopar genom alla enheter
                    CurrencyConverter.Convert(d);        // Konverterar priset
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid konvertering av valuta: {ex.Message}");
            }
        }

        // Sorterar listan enligt Office → PurchaseDate
        public List<Device> Sort(List<Device> items)
        {
            try
            {
                return items
                    .OrderBy(i => i.Office)             // Sortera efter kontor
                    .ThenBy(i => i.PurchaseDate)        // Sedan efter inköpsdatum
                    .ToList();                           // Returnera som lista
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sortering: {ex.Message}");
                return items;                             // Returnera osorterad lista vid fel
            }
        }

        // Bestämmer färgstatus (RED, YELLOW, Normal)
        public string GetStatus(Device d)
        {
            try
            {
                DateTime threeYears = d.PurchaseDate.AddYears(3);      // Datum då enheten blir 3 år
                DateTime yellow = threeYears.AddMonths(-6);            // Gul gräns
                DateTime red = threeYears.AddMonths(-3);               // Röd gräns

                if (DateTime.Today >= red)
                    return "RED";                                      // Mindre än 3 månader kvar

                if (DateTime.Today >= yellow)
                    return "YELLOW";                                   // Mindre än 6 månader kvar
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid statusberäkning: {ex.Message}");
            }

            return "Normal";                                           // Standardstatus
        }

        // Skriver ut alla enheter i tabellform
        public void PrintTable(List<Device> items)
        {
            try
            {
                // Skriver tabellhuvudet
                
                Console.WriteLine(" TYPE        BRAND       MODEL     OFFICE  PURCHASE DATE   USD PRICE   CURRENCY  LOCAL PRICE ");
                Console.WriteLine("______       ______      ______    ______  _____________   _________   ________  _____ _____ ");



                foreach (var d in items)
                {
                    // Beräkna statusfärg
                    string status = GetStatus(d);   // "RED", "YELLOW" eller "Normal"

                    // Sätt konsolfärg beroende på status
                    if (status == "RED")
                        Console.ForegroundColor = ConsoleColor.Red;       // Röd text
                    else if (status == "YELLOW")
                        Console.ForegroundColor = ConsoleColor.Yellow;    // Gul text
                    else
                        Console.ForegroundColor = ConsoleColor.White;     // Vit text

                    // Skriver en rad i tabellen (nu utan statuskolumn)
                    Console.WriteLine(
                        $" {d.Type,-10}  {d.Brand,-9}  {d.Model,-10}  {d.Office,-6}  {d.PurchaseDate.ToShortDateString(),-14}  {d.PriceUSD,-9}  {d.Currency,-8}  {Math.Round(d.LocalPrice, 2),-11} ");

                    // Återställ färg efter varje rad
                    Console.ResetColor();
                }

         
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid tabellutskrift: {ex.Message}");
            }
        }
    }
}

