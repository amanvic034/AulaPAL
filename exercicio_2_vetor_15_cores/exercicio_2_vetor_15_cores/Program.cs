
string[] nome = new string[4];
int[] idade = new int[4];
string[] sexo = new string[4];

for (int i = 0; i < 4; i++)
{
    Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();

    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite seu sexo ");
    sexo[i] =Console.ReadLine();
}

