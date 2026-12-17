using System;

namespace QodanaTestApp;

internal class Program
{
    private int _unusedField = 123;

    private static void Main(string[] args)
    {
        // 1. Ongebruikte variabele
        var unusedVariable = 42;

        // 2. Mogelijke NullReferenceException (geeft wel een warning, geen compile-fout)
        string? text = GetNullableText(false);
        Console.WriteLine(text.Length);

        // 3. Returnwaarde van string-methode wordt genegeerd
        string message = "hallo wereld";
        message.ToUpper();
        Console.WriteLine(message);

        // 4. Overbodige vergelijking met true en een conditie die altijd waar is
        int number = 10;
        bool isActive = true;
        if (isActive == true && number > 5)
        {
            Console.WriteLine("Altijd waar");
        }
        else
        {
            Console.WriteLine("Wordt nooit uitgevoerd");
        }

        // 5. Waarde wordt overschreven voordat die gebruikt is
        int value = 10;
        value = 20;
        Console.WriteLine(value);

        // 6. Leeg catch-blok (slikt de foutmelding stilletjes in)
        try
        {
            int parsed = int.Parse("geen-getal");
            Console.WriteLine(parsed);
        }
        catch (Exception)
        {
        }

        var helper = new Program();
        Console.WriteLine(helper.Add(3, 4, 99));
        Console.WriteLine(helper.GetNumber());
    }

    private static string? GetNullableText(bool hasText)
    {
        return hasText ? "tekst" : null;
    }

    // 7. Ongebruikte parameter
    private int Add(int a, int b, int unusedParam)
    {
        return a + b;
    }

    // 8. Onbereikbare code na return
    private int GetNumber()
    {
        return 5;
        Console.WriteLine("Onbereikbare code");
    }

    // 9. Ongebruikte methode (en veld)
    private void UnusedMethod()
    {
        Console.WriteLine(_unusedField);
    }
}
