// program006a-10to2
// Generátor pseudonáhodných čísel + hledání maxima a minima
// + převod nalezeného maxima z desítkové do dvojkové (binární) soustavy
//   postupným dělením dvěma a sbíráním zbytků (bez Convert.ToString(max, 2)).

Console.OutputEncoding = System.Text.Encoding.UTF8;

string again = "a";
while (again == "a")
{
    Console.Clear();
    Console.WriteLine("****************************************");
    Console.WriteLine("****** Převod maxima do binární ********");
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

    // ---------- PŘEVOD MAXIMA DO BINÁRNÍ SOUSTAVY ----------

    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.WriteLine($"Převod maxima ({max}) do binární soustavy:");

    if (max < 0)
    {
        // Záporná čísla tímto postupem nepřevádíme
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Maximum je záporné – záporné číslo se tímto postupem (dělením dvěma) nepřevádí.");
        Console.ResetColor();
    }
    else if (max == 0)
    {
        // Nula by cyklem neprošla ani jednou, proto ji vypíšeme zvlášť
        Console.Write("Binární zápis: ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("0");
        Console.ResetColor();
    }
    else
    {
        // Pole na zbytky – int má nejvýš 32 bitů, 32 míst tedy vždy stačí
        int[] remainders = new int[32];
        int count = 0;

        // Pomocná proměnná, aby se hodnota v max nezměnila
        int number = max;

        // Postupné celočíselné dělení dvěma; zbytek (0 nebo 1) je další binární číslice
        while (number > 0)
        {
            remainders[count] = number % 2;   // zbytek po dělení dvěma
            number = number / 2;              // celočíselný podíl jde do dalšího kroku
            count++;
        }

        // Zbytky vypíšeme OD POSLEDNÍHO K PRVNÍMU (první zbytek je nejnižší bit)
        Console.Write("Binární zápis: ");
        Console.ForegroundColor = ConsoleColor.Green;
        for (int i = count - 1; i >= 0; i--)
        {
            Console.Write(remainders[i]);
        }
        Console.ResetColor();
        Console.WriteLine();
    }
    Console.WriteLine("=============================");

    // ---------- OPAKOVÁNÍ PROGRAMU ----------

    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a");
    again = Console.ReadKey().KeyChar.ToString();
}
