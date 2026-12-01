

int[] idade = new int[6];
int[] altura = new int[6];
double[] peso = new double[6];
string[] nome = new string[6];  

for (int i = 0; i < 6; i++)
{
    Console.WriteLine("Digite seu peso em gramas ");
    peso[i] = double.Parse(Console.ReadLine());

    Console.WriteLine("Digite sua altura em cm ");
    altura[i] = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite seu nome ");
    nome[i] = Console.ReadLine();

    if (idade[i] > 20)
    {
        Console.WriteLine("Seu peso é " + peso[i]);
    }
}