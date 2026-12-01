
string[] sexo = new string[5];
int[] altura = new int[5];
int qtdhomem = 0;

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite seu sexo (m/f)" );
    sexo[i] = Console.ReadLine();
    Console.WriteLine("Digite sua altura ");
    altura[i] = int.Parse(Console.ReadLine());

    if (sexo[i] == "f")
    {
        Console.WriteLine("Sua altura é " + altura[i]);

    }
    if (sexo[i] == "m")
    {
        qtdhomem++;
    }
    Console.WriteLine("A quantidade de homens é " +  qtdhomem);
}