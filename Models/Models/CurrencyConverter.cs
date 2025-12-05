using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeInventory.Models
{
    // Klass som hanterar valutakonvertering
    public static class CurrencyConverter
    {
        // Växelkurser
        private static readonly decimal usdToEur = 0.826m; // USD → EUR
        private static readonly decimal usdToSek = 10.0m;  // USD → SEK

        // Metod för att konvertera USD till lokal valuta beroende på kontoret
        public static void Convert(Device d)
        {
            try
            {
                // Om kontoret ligger i Spanien
                if (d.Office == "Spain")
                {
                    d.Currency = "EUR";                    // Sätt lokal valuta
                    d.LocalPrice = d.PriceUSD * usdToEur;  // Konvertera USD till EUR
                }
                // Om kontoret ligger i Sverige
                else if (d.Office == "Sweden")
                {
                    d.Currency = "SEK";                    // Sätt lokal valuta
                    d.LocalPrice = d.PriceUSD * usdToSek;  // Konvertera USD till SEK
                }
                // Annars USA (ingen konvertering)
                else
                {
                    d.Currency = "USD";                    // Sätt lokal valuta
                    d.LocalPrice = d.PriceUSD;             // USD förblir USD
                }
            }
            catch (Exception ex)
            {
                // Om fel inträffar vid valutakonvertering
                Console.WriteLine($"Fel vid valutakonvertering: {ex.Message}");
            }
        }
    }
}
