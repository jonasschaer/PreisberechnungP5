namespace Preisberechnung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal PreisRaum1 = 180m; // Decimal wegen Preisangaben 
            const decimal PreisRaum2 = 240m;
            const decimal PreisRaum3 = 300m;
            const decimal PreisRaum4 = 360m;
            const decimal PreisRaum5 = 420m;

            Console.WriteLine("Räume:");
            Console.WriteLine("Raum 1: 12m², 180Fr./Monat");
            Console.WriteLine("Raum 2: 16m², 240Fr./Monat, + Schlagzeug");
            Console.WriteLine("Raum 3: 20m², 300Fr./Monat, + Schlagzeug");
            Console.WriteLine("Raum 4: 24m², 360Fr./Monat");
            Console.WriteLine("Raum 5: 28m², 420Fr./Monat, + Gesangsanlage\n");
            Console.WriteLine("Welchen Raum möchten Sie mieten? (1-5)");

            Console.Write("Raum: ");
            string EingabeRaum = Console.ReadLine();
            if (int.TryParse(EingabeRaum, out int Raum) && Raum >= 1 && Raum <= 5)
            {
                decimal PreisMonat = 0;
                switch (Raum)
                {
                    case 1:
                        PreisMonat = PreisRaum1;
                        break;
                    case 2:
                        PreisMonat = PreisRaum2;
                        break;
                    case 3:
                        PreisMonat = PreisRaum3;
                        break;
                    case 4:
                        PreisMonat = PreisRaum4;
                        break;
                    case 5:
                        PreisMonat = PreisRaum5;
                        break;
                }


                Console.Write("Sind Sie ein Mitglied? (j/n): ");
                string MitgliedJaNein = Console.ReadLine();
                if (MitgliedJaNein.ToLower() == "j")
                { 
                    Console.Write("Wie viele Stunden möchten Sie mieten?: ");
                    string EingabeStunden = Console.ReadLine(); // Später Parse in int, und prüfung ob es gültig ist
                    if (int.TryParse(EingabeStunden, out int Stunden) && Stunden >= 1 && Stunden <= 744)
                    {
                        Console.WriteLine("\nBerechnung:");
                        Console.WriteLine($"Raum {Raum} pro Stunde: {Stunden} * 15 = {Stunden * 15}Fr.");
                        Console.WriteLine($"Raum {Raum} pro Monat: {PreisMonat}Fr.");

                        decimal MinPreis = Math.Min(Stunden * 15, PreisMonat);
                        decimal MaxPreis = Math.Max(Stunden * 15, PreisMonat);
                        Console.WriteLine($"\nGesammt: {MinPreis}Fr.");
                    }
                    else
                        Console.WriteLine("Ungültige Eingabe. Bitte geben Sie eine Zahl zwischen 1 und 744 ein.");


                }
                else if (MitgliedJaNein.ToLower() == "n")
                {
                    Console.Write("Wie viele Stunden möchten Sie mieten?: ");
                    string EingabeStunden = Console.ReadLine();
                    if (int.TryParse(EingabeStunden, out int Stunden) && Stunden >= 1 && Stunden <= 744)
                    {
                        Console.WriteLine("\nBerechnung:");
                        Console.WriteLine($"Raum {Raum} pro Stunde: {Stunden} * 25 = {Stunden * 25}Fr.");
                        Console.WriteLine($"Raum {Raum} pro Monat: {PreisMonat}Fr.");
                    }
                    else
                        Console.WriteLine("Ungültige Eingabe. Bitte geben Sie eine Zahl zwischen 1 und 744 ein.");
                }
                else
                    Console.WriteLine("Ungültige Eingabe. Bitte geben Sie 'j' für Ja oder 'n' für Nein ein.");

            }
            else
                Console.WriteLine("Bitte geben Sie eine gültige Zahl ein.");
        }
    }
}
