

string[] cidades = new string[15];

for(int i = 0; i < 15; i++)
{
    Console.WriteLine("Digite uma cidade ");
    cidades[i] = Console.ReadLine();
}

for(int i = 0;i < 15; i++)
{
    Console.WriteLine("AQs cidades são: " + cidades[i]);
}