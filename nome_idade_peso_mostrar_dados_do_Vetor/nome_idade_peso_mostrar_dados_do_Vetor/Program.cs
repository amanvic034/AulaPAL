

int[] idade = new int[5];
int[] peso = new int[5];
string[] nome = new string[5];

for(int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());

    |Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();

    Console.WriteLine("Digite seu peso ");
    peso[i] = int.Parse(Console.ReadLine());
}

for(int i = 0;i < 5;i++)
{
    Console.WriteLine("As idades são: " + idade[i] + ". Os pesos são: " + peso[i] + ". Os nomes são: " + nome[i]);
}