

int cont = 1, n;
double resto3, resto4, resto5, qtd = 0;
while (cont <= 20)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());

    resto5 = n % 5;
    resto4 = n % 4;
    resto3 = n % 3;
    if (resto3 == 0)
    {
        Console.WriteLine("Este número é multiiplo de 3 ");
    }
    else if (resto4 == 0)
    {
        Console.WriteLine("Este número é multiplo de 4 ");
    }
    else if (resto5 == 0)
    {
        Console.WriteLine("Este número é multiplo de 5 ");
    }
    cont++;
}