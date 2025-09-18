
Console.WriteLine("Mata in en text:");
string input = Console.ReadLine() ?? string.Empty;
Console.WriteLine();

long totalsumma = 0;

for (int startIndex = 0; startIndex < input.Length; startIndex++)              // Loopa alla möjliga start- och slutpositioner
{
    for (int slutIndex = startIndex + 1; slutIndex < input.Length; slutIndex++)
    {
        string substring = input.Substring(startIndex, slutIndex - startIndex + 1);

        if (KorrektTal(substring))                              // Här anropas hjälpmetoden som är nedanför
        {
            for (int i = 0; i < input.Length; i++)              // Skriv ut hela input men med delsträngen i annan färg
            {
                if (i >= startIndex && i <= slutIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(input[i]);
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(input[i]);
                }
            }
            Console.WriteLine();

            totalsumma += long.Parse(substring);
        }
    }
}

Console.WriteLine();
Console.WriteLine($"Totalsumma = {totalsumma}");

// Hjälpmetod för att kontrollera att substringen är ett korrekt tal
static bool KorrektTal(string controlString)
{
    // Måste vara minst två tecken
    if (controlString.Length < 2)
        return false;

    // Alla tecken måste vara siffror
    foreach (char myCharacter in controlString)
    {
        if (!char.IsDigit(myCharacter))
            return false;
    }

    // Första och sista måste vara samma
    if (controlString[0] != controlString[controlString.Length - 1])
        return false;

    // Kolla att samma siffra inte finns i mitten
    for (int i = 1; i < controlString.Length - 1; i++)
    {
        if (controlString[i] == controlString[0])
            return false;
    }

    return true;
}
