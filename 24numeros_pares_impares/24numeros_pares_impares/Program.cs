int n;
double resto = 0, qtd = 0;

for (int i = 1; i <= 24; i++)
{
    Console.WriteLine("Digite um número ");
    
    n = int.Parse(Console.ReadLine());

    resto = i % 2;
    if (resto == 0)
    {
        Console.WriteLine("Este número é par ");
        qtd++;
    }
    else
    {
        Console.WriteLine("este número é ímpar ");
    }
   
  
}
Console.WriteLine("A quantidade de números pares é " + qtd);