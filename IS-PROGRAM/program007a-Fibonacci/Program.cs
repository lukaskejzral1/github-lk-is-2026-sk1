// program007a-Fibonacci
// Generátor pseudonáhodných čísel + hledání maxima a minima
// + vygenerování Fibonacciho posloupnosti, kde počet členů = nalezené maximum.
// Nepovinná část: součet zobrazených členů.

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Horní limit počtu členů: 92 členů (F0 až F91) i jejich součet se ještě vejdou do typu ulong.
// Při větším počtu by došlo k přetečení rozsahu.
const int MaxTerms = 92;

string again = "a";
while (again == "a")
{
    Console.Clear();
    Console.WriteLine("****************************************");
    Console.WriteLine("******** Fibonacciho posloupnost *******");
    Console.WriteLine("****************************************");
    Console.WriteLine();

    // ---------- VSTUPY (ošetřené pomocí TryParse) ----------

    Console.Write("Zadejte počet generovaných čísel (celé číslo > 0): ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste kladné celé číslo. Zadejte počet čísel znovu: ");
    }

    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu: ");
    }

    Console.Write("Zadejte horní mez (celé číslo): ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write($"Zadejte celé číslo větší nebo rovno {lowerBound}: ");
    }

    // ---------- GENERÁTOR ----------

    int[] myArray = new int[n];
    Random randomNumber = new Random();

    Console.WriteLine();
    Console.WriteLine("Náhodná čísla:");
    for (int i = 0; i < n; i++)
    {
        // Next(a, b) generuje čísla z intervalu <a; b), proto upperBound + 1
        myArray[i] = randomNumber.Next(lowerBound, upperBound + 1);
        Console.Write($"{myArray[i]}; ");
    }
    Console.WriteLine();

    // ---------- HLEDÁNÍ MAXIMA A MINIMA ----------

    int max = myArray[0];
    int min = myArray[0];
    int posMax = 0;
    int posMin = 0;

    for (int i = 1; i < n; i++)
    {
        // Ostrá nerovnost => zůstane pozice PRVNÍHO výskytu
        if (myArray[i] > max)
        {
            max = myArray[i];
            posMax = i;
        }
        if (myArray[i] < min)
        {
            min = myArray[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("=============================");

    // ---------- FIBONACCIHO POSLOUPNOST ----------

    Console.WriteLine();
    Console.WriteLine("=============================");

    if (max <= 0)
    {
        // Nekladný počet členů nedává smysl
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Maximum je {max} – pro nekladný počet prvků nelze posloupnost vygenerovat.");
        Console.ResetColor();
    }
    else
    {
        // Pomocná proměnná pro počet členů, aby hodnota v max zůstala zachována
        int count = max;

        if (count > MaxTerms)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Maximum {max} je příliš velké – vypíše se jen prvních {MaxTerms} členů (víc by se do typu ulong nevešlo).");
            Console.ResetColor();
            count = MaxTerms;
        }

        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {count}):");

        // first a second = dva poslední členy; začínáme čísly 0 a 1
        ulong first = 0;
        ulong second = 1;
        ulong sum = 0;

        Console.ForegroundColor = ConsoleColor.Green;
        for (int i = 0; i < count; i++)
        {
            // Vypíšeme aktuální člen; čárku dáváme jen mezi čísla, ne za poslední
            Console.Write(first);
            if (i < count - 1)
            {
                Console.Write(", ");
            }

            sum += first;

            // Další člen = součet dvou předchozích; "posuneme" dvojici o krok dál
            ulong next = first + second;
            first = second;
            second = next;
        }
        Console.ResetColor();
        Console.WriteLine();

        // Nepovinná část: součet zobrazených členů
        Console.WriteLine($"Součet zobrazených členů: {sum}");
    }
    Console.WriteLine("=============================");

    // ---------- OPAKOVÁNÍ PROGRAMU ----------

    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a");
    again = Console.ReadKey().KeyChar.ToString();
}
