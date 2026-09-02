int cont = 10, n, r;

Console.WriteLine("Digite um número ");
n = int.Parse(Console.ReadLine());

while (cont <= n)
{
   r = cont / 3;
    Console.WriteLine(+r);
    cont++;
}
