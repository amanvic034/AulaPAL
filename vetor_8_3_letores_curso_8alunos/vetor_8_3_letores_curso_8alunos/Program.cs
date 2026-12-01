

string[] nome = new string[8];
int[] idade = new int[8];
string[] curso = new string[8];

for (int i = 0; i < 8; i++)
{
    Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();
    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite seu curso ");
    curso[i] = Console.ReadLine();

    Console.WriteLine("Seu nome é " + nome[i]);
    Console.WriteLine("Sua idade é " + idade[i]);
    Console.WriteLine("Seu curso é " + curso[i]);

}