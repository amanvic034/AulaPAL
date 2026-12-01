
int n;
int[] vetor = new int[25];
double resto = 0, qtd = 0;

for (int i = 0; i < 25; i++) {
    Console.WriteLine("Digite um número ");
    n = int.Parse(Console.ReadLine());
    resto = n % 2;

    if (resto == 0)
    {
        Console.WriteLine("Este número é par ");
        qtd++;
    }
    else
    {
        Console.WriteLine("Este número não é par ");
    }
    Console.WriteLine("A quantidade de números pares é " + qtd);
    

}
