

int[] n = new int[20];
double resto = 0;

for (int i = 0; i < 20; i++)
{
    Console.WriteLine("Digite um número ");
    n[i] = int.Parse(Console.ReadLine());

    resto = n[i] % 5;

    if (resto == 0)
    {
        Console.WriteLine("Os valores multiplos de 5 são: " + n[i]);
    }
}