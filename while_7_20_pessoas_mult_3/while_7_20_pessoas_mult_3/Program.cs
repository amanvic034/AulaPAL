
int cont = 1, n, resto, qtd = 0;

while (cont <= 20)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());
    resto = cont % 3;

    if (resto == 0)
    {
        Console.WriteLine(cont++);
        qtd++;
        Console.WriteLine("A quantidade de multiplos de 3 é " + qtd);
    }
    else
    {
        Console.WriteLine("os números não são multiplos de 3");
    }
    cont++;
}