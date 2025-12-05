using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesApp
{
    internal class Device
    {
        public string ModelName { get; set; } // Modellnamn på enheten
        public decimal Price { get; set; } // Pris i USD
        public DateTime PurchaseDate { get; set; } // Datum när enheten köptes

        // Konstruktor: används för att skapa en Device med angivna värden
        public Device(string modelName, decimal price, DateTime purchaseDate)
        {
            ModelName = modelName; // Tilldelar modellnamn
            Price = price; // Tilldelar pris
            PurchaseDate = purchaseDate; // Tilldelar köpdatum
        }

        // Virtuell metod som kan överskrivas av subklasser för att visa info
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Model: {ModelName}, Price: {Price} USD, Purchased on: {PurchaseDate.ToShortDateString()}");
            // Skriver ut modell, pris och datum på konsolen
        }
    }
}

