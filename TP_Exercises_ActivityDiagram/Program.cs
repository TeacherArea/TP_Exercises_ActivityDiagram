using System.Reflection;

namespace TP_Exercises_ActivityDiagram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till \"11 Övningar\"!");
            //One_OddOrEven();
            //Two_HigherLower();
            Three_FiftyIntegers();
            Four_Temperature();
            Five_HighestNumber();
            Six_BinarySearch();
            Seven_ListsOfNumbers();
            Eight_SelectionSort();
            Nine_CountVowels();
            Ten_PrimeNumbers();
            Eleven_AddFromList();
        }

        private static void One_OddOrEven()
        {
            Console.WriteLine("\n1. En undersökning om ett tal är udda eller jämt.");
            Console.Write("Skriv in ett heltal: ");
            if (int.TryParse(Console.ReadLine(), out int NumberOne))
            {
                if (NumberOne % 2 == 0) Console.WriteLine($"{NumberOne} är ett jämt tal.");
                else Console.WriteLine($"{NumberOne} är ett udda tal.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }

        private static void Two_HigherLower()
        {
            Console.WriteLine("\n2. Ett test för att se vilket av två tal som är störst.");
            Console.Write("Skriv in det första heltalet: ");
            
            if (int.TryParse(Console.ReadLine(), out int NumberOne))
            {
                Console.Write("Skriv in det andra heltalet: ");
                if (int.TryParse(Console.ReadLine(), out int NumberTwo))
                {
                    if (NumberOne > NumberTwo) Console.WriteLine($"{NumberOne} är större än {NumberTwo}.");
                    else if (NumberOne < NumberTwo) Console.WriteLine($"{NumberOne} är mindre än {NumberTwo}.");
                    else Console.WriteLine($"{NumberOne} och {NumberTwo} är lika.");
                }
                else Console.WriteLine("Vänligen skriv in ett heltal.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }

        private static void Three_FiftyIntegers()
        {
            Console.WriteLine("\n3. En beräkning av summan av de första 50 heltalen.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Four_Temperature()
        {
            Console.WriteLine("\n4. En beräkning av medeltemperatur.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Five_HighestNumber()
        {
            Console.WriteLine("\n5. En undersökning av flera slumpivsa heltal för att se vilket som är det största av dem");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Six_BinarySearch()
        {
            Console.WriteLine("\n6. En sökalgoritm, som tar en lista på 10 nummer och letar efter ett önskat nummer i den.");
            Console.Write("Skriv in ett heltal för att söka efter i listan: ");

            if (int.TryParse(Console.ReadLine(), out int SearchedNumber))
            {
                int[] array = { 2, 3, 7, 8, 10, 13, 14, 17, 18, 20 };
                int start = 0;
                int end = array.Length - 1;

                bool matched = false;

                while (start <= end)
                {
                    int middle = start + (end - start) / 2;
                    if (array[middle] == SearchedNumber) matched = true;
                    if (array[middle] < SearchedNumber) start = middle + 1;
                    else end = middle - 1;
                }

                if (matched) Console.WriteLine($"Talet {SearchedNumber} finns i listan.");
                else Console.WriteLine("Talet finns inte i listan.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }
        private static void Seven_ListsOfNumbers()
        {
            Console.WriteLine("\n7. Från en lista med nummer väljs här enbart de jämna ut.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Eight_SelectionSort()
        {
            Console.WriteLine("\n8. En sorteringsalgoritm: Seclection Sort. Den tar en osorterad lista med nummer, och gör den sorterad.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Detta är en lite svårare, men frivillig övning, testa gärna. Och: byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Nine_CountVowels()
        {
            Console.WriteLine("\n9. Denna metod tar ut alla vokaler i en mening, och visar upp enbart dem.");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Ten_PrimeNumbers()
        {
            Console.WriteLine("\n10. Kontroll av ett heltal är ett primtal eller inte");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Eleven_AddFromList()
        {
            Console.WriteLine("\n11. Metoden söker igenom en lista med tal, och försöker hitta två som kan adderas till ett valfritt måltal");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Byt denna rad mot din lösning.");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
