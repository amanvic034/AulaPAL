
double resto = 0;
int n;
for(int i = 0; i <= 15; i++)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());

    resto = n % 6;

    if (n == 0)
    {
        Console.WriteLine("Esse número é multiplo de 6 ");
    }
    else
    {
        Console.WriteLine("Esse número não é multiplo de 6 ");
    }
}