using System;

Calculator calc = new Calculator();

while (true)
{
    // Перше число
    Console.Write("Gib mir die erste Zahl ein: ");
    double a;
    while (!double.TryParse(Console.ReadLine(), out a))
    {
        Console.Write("Gib mir eine reelle Zahl ein: ");
    }

    // Операція
    string? op;
    while (true)
    {
        Console.Write("Gib mir die Operation (+, -, *, /) ein: ");
        op = Console.ReadLine()?.Trim();

        if (calc.IsValidOperation(op))
            break;

        Console.WriteLine("Ungültige Operation! Versuche nochmal.");
    }

    double result = 0;

    // Друге число + обчислення
    while (true)
    {
        Console.Write("Gib mir die zweite Zahl ein: ");
        double b;
        while (!double.TryParse(Console.ReadLine(), out b))
        {
            Console.Write("Gib mir eine reelle Zahl ein: ");
        }

        try
        {
            result = calc.Calculate(a, b, op!);
            break;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Man kann nicht durch 0 teilen! Bitte gib die zweite Zahl nochmal ein.");
        }
    }

    Console.WriteLine($"Ergebnis: {result}");

    // Запит на повтор
    while (true)
    {
        Console.Write("Noch einmal? (j/n): ");
        string? again = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(again))
        {
            Console.WriteLine("Eingabefehler! Bitte antworte mit j/ja oder n/nein.");
            continue;
        }

        if (calc.IsYes(again))
        {
            Console.WriteLine("------");
            break;
        }

        if (calc.IsNo(again))
        {
            Console.WriteLine("Programm beendet.");
            return;
        }

        if (calc.LooksLikeYes(again))
        {
            Console.Write("Meinst du 'ja'? (j/n): ");
            string? confirm = Console.ReadLine();

            if (calc.IsYes(confirm))
            {
                Console.WriteLine("------");
                break;
            }
            else if (calc.IsNo(confirm))
            {
                continue;
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe! Bitte antworte mit j/ja oder n/nein.");
                continue;
            }
        }

        if (calc.LooksLikeNo(again))
        {
            Console.Write("Meinst du 'nein'? (j/n): ");
            string? confirm = Console.ReadLine();

            if (calc.IsYes(confirm))
            {
                Console.WriteLine("Programm beendet.");
                return;
            }
            else if (calc.IsNo(confirm))
            {
                continue;
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe! Bitte antworte mit j/ja oder n/nein.");
                continue;
            }
        }

        Console.WriteLine("Ungültige Eingabe! Bitte antworte mit j/ja oder n/nein.");
    }
}