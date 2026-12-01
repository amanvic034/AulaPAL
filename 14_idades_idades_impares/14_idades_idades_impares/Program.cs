

int[] idade = new int[14];
double resto = 0;

for (int i = 0; i < 14; i++)
{
    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());

    resto = idade[i] % 2;
    if (resto != 0)
    {
        Console.WriteLine("As idades ímopares são:" + idade[i]);
    }
}