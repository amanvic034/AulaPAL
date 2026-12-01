
int[] vetor = new int[20];
double resto = 0, qtd = 0;
int n;

for(int i = 0; i < 20; i++)
{
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());

    resto = n % 2;

    if (resto == 0)
    {
        qtd++;
    }
    else
    {
        Console.WriteLine("Este número é ímpar ");
    }

  
    
}
Console.WriteLine("A quantidade de números pares é " + qtd);

