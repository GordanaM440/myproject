1. AssetsApp
 Detta projekt är ett enkelt asset-management-system där användaren kan:
 Lägga till datorer (Computer)
 Lägga till telefoner (Phone)
 Visa en sorterad lista över alla assets
 Se vilka assets som närmar sig 3 år (markeras i rött)
Projektet använder arv och polymorfism:
Device → Computer och Phone.
Struktur:
Program.cs Huvudfilen där programmet startar (Main-metoden).
Innehåller:
Meny
Inmatning av Computer och Phone
Listan över alla devices
Sorteringslogiken
Utskrift med färgmarkering
Device.cs
Basklass för alla typer av enheter.
Har tre egenskaper:
ModelName
Price
PurchaseDate
Har en virtuell metod: DisplayInfo() som skrivs över i subklasserna.
Computer.cs
Ärver från Device.
Lägger till egenskaper:
Brand
Har egen DisplayInfo().
Phone.cs
Ärver från Device.
Lägger till egenskaper:
Brand
OS
Har egen DisplayInfo().
UML-klassdiagram
                ┌─────────────────────┐
                │      Device         │
                ├─────────────────────┤
                │ - ModelName: string │
                │ - Price: decimal    │
                │ - PurchaseDate: DateTime │
                ├─────────────────────┤
                │ + DisplayInfo(): virtual │
                └───────────┬─────────┘
                            │
        ┌───────────────────┴───────────────────┐
        │                                       │
┌─────────────────────┐                 ┌─────────────────────┐
│      Computer        │                 │        Phone        │
├─────────────────────┤                 ├─────────────────────┤
│ - Brand: string      │                 │ - Brand: string     │
│ - Ram: int           │                 │ - OS: string        │
├─────────────────────┤                 ├─────────────────────┤
│ + DisplayInfo()      │                 │ + DisplayInfo()     │
└─────────────────────┘                 └─────────────────────┘
2. DevicesApp
   Koden är ett enkelt inventarie-/device-register där användaren kan:
 Lägga till laptops
 Lägga till mobiltelefoner
 Visa alla laptops
 Visa alla mobiltelefoner
 Avsluta programmet
Allting bygger på arv, där Laptop och MobilePhone ärver från basklassen Device.
Programmet använder:
 Arv
Laptop och MobilePhone ärver Device.
 Polymorfism
Båda överskriver DisplayInfo().
 Listor för lagring
List<Laptop>
List<MobilePhone>
Try/catch
För att skydda mot felaktig inmatning.
 Foreach-loopar
För att skriva ut alla devices.
UML-diagram
                     ┌────────────────────────┐
                     │        Device          │
                     ├────────────────────────┤
                     │ - ModelName: string    │
                     │ - Price: decimal       │
                     │ - PurchaseDate: DateTime │
                     ├────────────────────────┤
                     │ + DisplayInfo(): void  │
                     └───────────┬────────────┘
                                 │
            ┌────────────────────┴─────────────────────┐
            │                                          │
 ┌────────────────────────┐                ┌────────────────────────────┐
 │        Laptop          │                │       MobilePhone          │
 ├────────────────────────┤                ├────────────────────────────┤
 │ - Brand: string        │                │ - Brand: string            │
 │ - Ram: int             │                │ - OperatingSystem: string  │
 ├────────────────────────┤                ├────────────────────────────┤
 │ + DisplayInfo(): void  │                │ + DisplayInfo(): void      │
 └────────────────────────┘                └────────────────────────────┘
3. Models
   Projektet består av fyra huvuddelar:
Program.cs – Startpunkten, kör flödet
Device.cs – Modell/klass som beskriver en enhet
DeviceService.cs – Logiken för datahantering
CurrencyConverter.cs – Valutakonvertering
Alla klasser samarbetar enligt ett enkelt lager-baserat system:
Program → anropar Service
Service → anropar Converter och arbetar på Device-objekt
Device → är bara data
Låt oss förklara varje del mer detaljerat
 Program.cs – Kontrollerar programflödet
Detta är huvudprogrammet som:
 skapar en lista av Device-objekt
 skapar DeviceService
 kör metoderna i rätt ordning:
ConvertCurrencies
Sort
PrintTable
Program.cs gör ingen logik själv – den delegerar allt till DeviceService.
UML-diagram
                             ┌──────────────────────┐
                             │       Program        │
                             ├──────────────────────┤
                             │ + Main()             │
                             └─────────┬────────────┘
                                       │ uses
                                       ▼
                     ┌───────────────────────────────────┐
                     │          DeviceService            │
                     ├───────────────────────────────────┤
                     │ + ConvertCurrencies(List<Device>) │
                     │ + Sort(List<Device>): List<Device>│
                     │ + GetStatus(Device): string       │
                     │ + PrintTable(List<Device>)        │
                     └───────────┬───────────────────────┘
                                 │ uses
                                 ▼
                  ┌───────────────────────────────────┐
                  │        CurrencyConverter           │
                  ├───────────────────────────────────┤
                  │ - usdToEur: decimal               │
                  │ - usdToSek: decimal               │
                  ├───────────────────────────────────┤
                  │ + Convert(Device)                 │
                  └───────────────────────────────────┘

                                ▲
                                │ uses
                                │
                   ┌──────────────────────────────────┐
                   │              Device               │
                   ├──────────────────────────────────┤
                   │ + Type: string                   │
                   │ + Brand: string                  │
                   │ + Model: string                  │
                   │ + Office: string                 │
                   │ + PurchaseDate: DateTime         │
                   │ + PriceUSD: decimal              │
                   │ + Currency: string               │
                   │ + LocalPrice: decimal            │
                   └──────────────────────────────────┘

