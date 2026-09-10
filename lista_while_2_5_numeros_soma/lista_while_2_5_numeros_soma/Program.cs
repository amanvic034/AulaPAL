int cont = 1, n;
double soma = 0;

while (cont <= 5)
{
    Console.WriteLine("Digite um número");
    n = int.Parse(Console.ReadLine());

    soma = soma + n;
    cont++;
}
Console.WriteLine("O resultado da soma é " + soma);