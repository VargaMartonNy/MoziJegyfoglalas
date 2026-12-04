using System;
using System.Text;

namespace MoziJegyfoglalasDoga
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            Console.WriteLine($"{"Sorszám", -10} {"Státusz", 10} {"Ár", 10}\n");
            for(int i = 0; i<Foglalt.Length; i++)
            { 
                if (Foglalt[i])
                {
                    Console.WriteLine($"{$"{i+1}. hely",-10} {"X",10} {$"{HelyAra(i+1)}Ft",10}");
                }
                else
                {
                    Console.WriteLine($"{$"{i + 1}. hely",-10} {"O",10} {$"{HelyAra(i + 1)}Ft",10}");
                }
            }
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            int reserve;
            while (true) 
            {
                reserve = SzamBekeres("Kérem adja meg a lefoglalni kívánt hely számát: ");

                if (!(reserve >= 1 && reserve <= 20))
                {
                    Console.WriteLine($"A helyek sorszáma 1-20 -ig terjed. Kérem válasszon a tartományon belül.");
                    continue;
                }

                if (!Foglalt[reserve-1])
                {
                    Foglalt[reserve - 1] = true;
                    Console.WriteLine($"Jegyár: {HelyAra(reserve)}Ft");
                    break;
                }
                Console.WriteLine($"A(z) {reserve} sorszámú hely már foglalt!");
                
            }
            
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            int reserve;
            while (true)
            {
                reserve = SzamBekeres("Kérem adja meg a lemondani kívánt hely számát: ");

                if (!(reserve >= 1 && reserve <= 20))
                {
                    Console.WriteLine($"A helyek sorszáma 1-20 -ig terjed. Kérem válasszon a tartományon belül.");
                    continue;
                }

                if (Foglalt[reserve - 1])
                {
                    Foglalt[reserve - 1] = false;
                    Console.WriteLine($"{reserve} sorszámú helylefoglalás lemondva");
                    break;
                }
                Console.WriteLine($"A(z) {reserve} sorszámú hely nincs lefoglalva!");

            }

        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
        }
    }
}
