

string[] nomes = new string[12];



for (int i = 0; i < 12; i++)
{
    Console.WriteLine("Digite o nome de um cantor ");
    nomes[i] = Console.ReadLine();



}

for(int i = 0; i < 12; i++)
{
    Console.WriteLine("Os nomes são: " + nomes[i]);
}

