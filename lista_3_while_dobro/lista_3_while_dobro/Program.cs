int cont = 1, dobro = 0, n;

Console.WriteLine("Digite um número ");
n = int.Parse(Console.ReadLine());

while (cont <= n )
{
    dobro = n * 2;
    cont++;
    Console.WriteLine("Os resultados são " + dobro);
}