namespace ConsoleApp15
{
    internal class Program
    {
        static string cestaSoubor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "retezce.txt");
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] vyberMoznosti = { "vytvorit retezec", "zobrazit retezce", "převod na římská čísla", "konec programu" };
            int vybranyIndex = 0;
            bool konec = false;

            while (!konec)
            {
                Console.Clear();
                Console.WriteLine("=== generátor retezcu ===");
                Console.WriteLine("==========================");

                for (int i = 0; i < vyberMoznosti.Length; i++)
                {
                    if (i == vybranyIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {vybranyIndex} <");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"{vyberMoznosti[i]}");
                    }
                }

                ConsoleKeyInfo klavesa = Console.ReadKey();

                switch (klavesa.Key)
                {
                    case ConsoleKey.UpArrow:
                        vybranyIndex = (vybranyIndex == 0) ? vyberMoznosti.Length - 1 : vybranyIndex - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        vybranyIndex = (vybranyIndex == vyberMoznosti.Length - 1) ? 0 : vybranyIndex + 1;
                        break;
                    case ConsoleKey.Enter:

                        if (vybranyIndex == 0) vytvoritRetezec();
                        else if (vybranyIndex == 1) zobrazitRetezec();
                        else if (vybranyIndex == 2) prevodNaRimskaCisla();
                        else if (vybranyIndex == 3) konec = true;


                        if (!konec)
                        {
                            Console.WriteLine("operace dokončena");
                            while (Console.ReadKey(true).Key != ConsoleKey.Enter) ;
                        }
                        break;
                }
            }
        }

        private static void prevodNaRimskaCisla()
        {
            Console.Clear();
            if (!File.Exists(cestaSoubor))
            {
                Console.WriteLine("nic nebylo nalezeno");
                return;
            }

            string[] radky = File.ReadAllLines(cestaSoubor);
            string[] rimskaTabulka = { "0", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };

            Console.WriteLine("Převod číslic na římská");

            foreach(string radek in radky)
            {
                foreach(char c in radek)
                {
                    if (char.IsDigit(c))
                    {
                        int cislo = int.Parse(c.ToString());
                        Console.Write(rimskaTabulka[cislo] + " ");
                    }
                }
            }
        }

        private static void zobrazitRetezec()
        {
            Console.Clear();
            if (!File.Exists(cestaSoubor))
            {
                Console.WriteLine("nebylo nic nalezeno");
            }

            Console.WriteLine("ulozene retezce");
            string[] radky = File.ReadAllLines(cestaSoubor);
            for(int i = 0; i < radky.Length; i++)
            {
                Console.WriteLine($"{i + 1}.{radky[i]}");
            }
        }

        private static void vytvoritRetezec()
        {
            Console.Clear();
            Console.WriteLine("Vyberte jednu z možmostí: 1. čísla - 2. znaky");

            string volba = Console.ReadLine();
            while (volba != "1" && volba != "2")
            {
                Console.WriteLine("Vyberte jednu z možností");
                volba = Console.ReadLine();
            }

            Console.WriteLine("Zadejte počet znaků");
            int pocet;

            while (int.TryParse(Console.ReadLine(), out pocet) || pocet <= 0)
            {
                Console.WriteLine("zadejte platnou možnost");
            }

            string dostupneZnaky = (volba == "1") ? "0123456789" : "@/!@#$%^&*()-_+=[]{}";
            Random rnd = new Random();
            char[] vysledek = new char[pocet];

            for(int i = 0; i < vysledek.Length; i++)
            {
                vysledek[i] = dostupneZnaky[rnd.Next(dostupneZnaky.Length)];
            }

            string finalniRetezec = new string(vysledek);
            Console.WriteLine($"generování je hotové {finalniRetezec}");

            try
            {
                File.AppendAllText(cestaSoubor, finalniRetezec + Environment.NewLine);
                Console.WriteLine("retezec byl ulozen");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"chyba pri ukladani {ex.Message}");
            }
        }
    }
}
