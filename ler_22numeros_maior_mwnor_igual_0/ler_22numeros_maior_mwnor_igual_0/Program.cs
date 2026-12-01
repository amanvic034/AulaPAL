

int cont = 1, n;

while ( cont <= 22)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse( Console.ReadLine() );

    if (n == 0)
    {
        Console.WriteLine("Esse número é igual a 0 ");
    }
    else if (n < 0)
    {
        Console.WriteLine("Esse número é menor que 0 ");
    }
    else if (n > 0)
    {
        Console.WriteLine("Esse número é maior que 0 ");
    }
    cont++;
}