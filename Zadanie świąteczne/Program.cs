Console.WriteLine("Witaj użytkowniku");
Console.WriteLine("Podaj ilość pięter choinki od 3 do 15: ");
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
        Console.WriteLine("Podaj liczbę od 3 do 15: ");
    }
}
for (int i = 1; i <= pietra; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(bombki[j % bombki.Length]);
    }
    Console.WriteLine();
}
