Console.WriteLine("Witaj użytkowniku");
Console.WriteLine("Podaj ilość pięter choinki");
try
{
	if (int.TryParse(Console.ReadLine(), out int pientra))
	{
		for (int x = 3; pientra < x;)
		{
			Console.WriteLine("Podaj liczbę większą od 2");
			return;
		}
        for (int x = 3; x <= pientra;)
		{
			for (int z = 5; pientra <= z;)
			{
                Console.WriteLine(" *");
				Console.WriteLine("/ \\");
				return;
			}
		}
	}
}
catch
{

}