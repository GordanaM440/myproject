using System;
using System.Collections.Generic;
using System.Text;



namespace OfficeInventory.Models
{
    // Klass som representerar en enhet
    public class Device
    {
        public string Type { get; set; }           // Typ av enhet (t.ex. Phone, Computer)
        public string Brand { get; set; }          // Märke
        public string Model { get; set; }          // Modell
        public string Office { get; set; }         // Vilket kontor (Spain, Sweden, USA)
        public DateTime PurchaseDate { get; set; } // Inköpsdatum
        public decimal PriceUSD { get; set; }      // Pris i USD
        public string Currency { get; set; }       // Lokal valuta baserat på kontoret
        public decimal LocalPrice { get; set; }    // Pris i lokal valuta
    }
}
