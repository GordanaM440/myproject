using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesApp
{
    internal class MobilePhone : Device
    {
        public string Brand { get; set; } // Märke på mobilen, t.ex. iPhone
        public string OperatingSystem { get; set; } // Operativsystem, t.ex. iOS eller Android

        // Konstruktor: skickar vissa värden till bas-klassen Device med base()
        public MobilePhone(string brand, string modelName, decimal price, DateTime purchaseDate, string os)
            : base(modelName, price, purchaseDate)
        {
            Brand = brand; // Tilldelar märket
            OperatingSystem = os; // Tilldelar operativsystem
        }

        // Överskriven metod för att visa detaljerad info om mobiltelefon
        public override void DisplayInfo()
        {
            Console.WriteLine($"Mobile Phone Brand: {Brand}, Model: {ModelName}, OS: {OperatingSystem}, Price: {Price} USD, Purchased on: {PurchaseDate.ToShortDateString()}");
            // Skriver ut brand, modell, OS, pris och datum
        }
    }
}

