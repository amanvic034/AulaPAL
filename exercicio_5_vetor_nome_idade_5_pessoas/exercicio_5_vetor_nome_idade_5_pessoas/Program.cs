

string[] nome = new string[5];
int[] idade = new int[5];

for(int i = 0; i < 5;  i++)
{
    Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();

    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());
}