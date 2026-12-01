



double resto;
int[] num = new int[10];

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Digite um número ");
    num[i] = int.Parse(Console.ReadLine());

    resto = num[i] % 2;
    if (resto == 0)
    {
        Console.WriteLine("é par " + num[i]);
    }
}