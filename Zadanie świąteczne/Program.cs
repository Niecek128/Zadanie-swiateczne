Console.WriteLine("Witaj użytkowniku");
Console.Write("Podaj ilość pięter choinki od 3 do 15: ");
char [] bombki = { 'o', '@', '*', '#', '-'};
int pietra;
while (true)
{
    if (int.TryParse(Console.ReadLine(), out pietra) && pietra >= 3 && pietra <= 15)
    {
        break;
    }
    else
    {
        Console.Write("Podaj liczbę od 3 do 15: ");
    }
}
Console.WriteLine(new string(' ', pietra) + " *");
for (int a = 1; a <= pietra * 2;)
{
    for (int b = 0; b < 2; b++)
    {
        if (a == pietra * 2 + 1)
        {
            a++;
            break;
        }
        if (a % 2 == 0 && a != 0)
        {
            Console.WriteLine(new string(' ', pietra - a / 2) + "/" + new string('_', a + 1) + "\\");
        }
        else
        {
            char[] r_bombki = new char[b + 1 + a / 2 * 2];
            for (int r = 0; r < b + 1 + a / 2 * 2; r++)
            {
                r_bombki[r] = bombki[new Random().Next(0, bombki.Length)];
            }
            Console.WriteLine(new string(' ', pietra - b - a / 2) + '/' + new string(r_bombki) + "\\");
        }
        a++;
    }
}
if (pietra <= 5)
{
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.Write(new string(' ', pietra) + "|_|");
    Console.Write("|@|" + "|-|" + "|*|");

}
else if (pietra <= 9)
{
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.Write(new string(' ', pietra ) + "|_|");
    Console.Write("|@|" + "|-|" + "|*|");
}
else if (pietra <= 15)
{
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.WriteLine(new string(' ', pietra) + "| |");
    Console.Write(new string(' ', pietra ) + "|_|");
    Console.Write("|@|" + "|-|" + "|*|");
}