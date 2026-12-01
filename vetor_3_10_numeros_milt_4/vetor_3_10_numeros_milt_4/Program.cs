int[] vetor = new int[10];
double resto;
for (int i = 0; i < 10; i++)
{
    Console.WriteLine("digite um numero:");
    vetor[i] = int.Parse(Console.ReadLine());
    resto = vetor[i] % 4;
    if (resto == 0)
    {
        Console.WriteLine(vetor[i] + "multiplo de 4 ");
    }

}

