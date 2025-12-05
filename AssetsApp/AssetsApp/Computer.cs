using System;
using System.Collections.Generic;
using System.Text;

namespace AssetsApp
{
    internal class Computer : Device
    {
        public string Brand { get; set; } // Märke
        public int Ram { get; set; }      // RAM i GB

        // Konstruktor som skickar vissa värden till bas-klassen
        public Computer(string brand, string modelName, decimal price, DateTime purchaseDate, int ram)
            : base(modelName, price, purchaseDate)
        {
            Brand = brand; // Tilldelar märke
            Ram = ram;     // Tilldelar RAM
        }

        // Överskriver DisplayInfo för datorer
        public override void DisplayInfo()
        {
            Console.WriteLine($"Computer: {Brand} {ModelName}, RAM: {Ram} GB, Price: {Price}, Purchased: {PurchaseDate.ToShortDateString()}");
            // Skriver ut detaljerad info
        }
    }
}
