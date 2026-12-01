

string[] nome = new string[5];
int[] peso = new int[5];

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();

    Console.WriteLine("Digite seu peso ");
    peso[i] = int.Parse(Console.ReadLine());

    if (peso[i] > 85)
    {
        Console.WriteLine("O seu nome é " + nome[i]);
        Console.WriteLine("O seu pesdo é " + peso[i]);
    }
}