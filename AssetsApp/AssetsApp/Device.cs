using System;
using System.Collections.Generic;
using System.Text;

namespace AssetsApp
{
    internal class Device
    {

        public string ModelName { get; set; }       // Modellnamn
        public decimal Price { get; set; }          // Pris
        public DateTime PurchaseDate { get; set; }  // Köpedatum

        // Konstruktor för Device
        public Device(string modelName, decimal price, DateTime purchaseDate)
        {
            ModelName = modelName;       // Tilldelar modellnamn
            Price = price;               // Tilldelar pris
            PurchaseDate = purchaseDate; // Tilldelar köpdatum
        }

        // Virtuell metod för att visa info, kan överskrivas i subklasser
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{GetType().Name}: {ModelName}, Price: {Price}, Purchased: {PurchaseDate.ToShortDateString()}");
            // Skriver typ, modell, pris och datum
        }
    }
}

