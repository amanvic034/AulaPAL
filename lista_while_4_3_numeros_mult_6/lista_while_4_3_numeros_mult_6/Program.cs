
int cont = 1, n, mult;

while (cont <= 3)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());

    mult = n * 6;
    cont++;
    Console.WriteLine("Os resultados são " + mult);
}