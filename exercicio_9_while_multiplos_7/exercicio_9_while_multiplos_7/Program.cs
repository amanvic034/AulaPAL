
int cont = 0, n;
double resto = 0;

while (cont <= 15)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());

    resto = cont % 7;

    if (cont == 0)
    {
        Console.WriteLine("Esse número é multiplo de 7 ");
    }
    else
    {
        Console.WriteLine("Esse número não é multiplo de 7");
    }
        cont++;
}
