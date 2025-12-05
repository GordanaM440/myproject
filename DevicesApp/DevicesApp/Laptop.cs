using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesApp
{
    internal class Laptop : Device
    {
        public string Brand { get; set; } // Märke på laptopen, t.ex. MacBook
        public int Ram { get; set; } // RAM i GB

        // Konstruktor: skickar vissa värden till bas-klassen Device med base()
        public Laptop(string brand, string modelName, decimal price, DateTime purchaseDate, int ram)
            : base(modelName, price, purchaseDate)
        {
            Brand = brand; // Tilldelar märket
            Ram = ram; // Tilldelar RAM
        }

        // Överskriven metod för att visa detaljerad info om laptop
        public override void DisplayInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Model: {ModelName}, RAM: {Ram} GB, Price: {Price} USD, Purchased on: {PurchaseDate.ToShortDateString()}");
            // Skriver ut brand, modell, RAM, pris och datum
        }
    }
}
