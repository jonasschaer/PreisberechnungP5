namespace Preisberechnung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal PreisRaum1 = 180m;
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

            // Raum auswählen
            Console.Write("Welchen Raum möchten Sie mieten? (1-5): ");

            int Raum;

            while (!int.TryParse(Console.ReadLine(), out Raum) || Raum < 1 || Raum > 5)
            {
                Console.Write("Ungültige Eingabe. Bitte geben Sie eine Zahl zwischen 1 und 5 ein: ");
            }

            // Monatspreis bestimmen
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

            // Mitgliedschaft abfragen
            Console.Write("Sind Sie ein Mitglied? (j/n): ");

            string MitgliedJaNein = Console.ReadLine().ToLower();

            while (MitgliedJaNein != "j" && MitgliedJaNein != "n")
            {
                Console.Write("Ungültige Eingabe. Bitte geben Sie 'j' oder 'n' ein: ");
                MitgliedJaNein = Console.ReadLine().ToLower();
            }

            // Stunden abfragen
            Console.Write("Wie viele Stunden möchten Sie mieten?: ");

            int Stunden;

            while (!int.TryParse(Console.ReadLine(), out Stunden) || Stunden < 1 || Stunden > 744)
            {
                Console.Write("Ungültige Eingabe. Bitte geben Sie eine Zahl zwischen 1 und 744 ein: ");
            }

            // Stundenpreis bestimmen
            decimal PreisStunde;

            if (MitgliedJaNein == "j")
            {
                PreisStunde = 15;
            }
            else
            {
                PreisStunde = 25;
            }

            decimal GesamtStunden = Stunden * PreisStunde;

            // Berechnung ausgeben
            Console.WriteLine("\nBerechnung:");
            Console.WriteLine($"Raum {Raum} pro Stunde: {Stunden} * {PreisStunde} = {GesamtStunden}Fr.");
            Console.WriteLine($"Raum {Raum} pro Monat: {PreisMonat}Fr.");

            if (MitgliedJaNein == "j")
            {
                decimal MinPreis = Math.Min(GesamtStunden, PreisMonat);
                Console.WriteLine($"\nGesamt: {MinPreis}Fr.");
            }
            else
            {
                Console.WriteLine($"\nGesamt: {GesamtStunden}Fr.");
            }
        }
    }
}
