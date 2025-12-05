using System;
using System.Collections.Generic;
using System.Text;

namespace AssetsApp
{
    internal class Phone : Device
    {
        public string Brand { get; set; } // Märke
        public string OS { get; set; }    // Operativsystem

        // Konstruktor som skickar vissa värden till bas-klassen
        public Phone(string brand, string modelName, decimal price, DateTime purchaseDate, string os)
            : base(modelName, price, purchaseDate)
        {
            Brand = brand; // Tilldelar märke
            OS = os;       // Tilldelar OS
        }

        // Överskriver DisplayInfo för telefoner
        public override void DisplayInfo()
        {
            Console.WriteLine($"Phone: {Brand} {ModelName}, OS: {OS}, Price: {Price}, Purchased: {PurchaseDate.ToShortDateString()}");
            // Skriver ut detaljerad info
        }
    }
}
