
int[] vetor = new int[10];
double resto, soma = 0;
int n;

for (int i = 0; i < 10; i++) {
    Console.WriteLine("Digite um número ");
    vetor[i] = int.Parse(Console.ReadLine());

    resto = vetor[i] % 3;

    if (resto == 0)
    {
        soma = soma + vetor[i];
        Console.WriteLine("O resultado da soma é " + soma);
    }
}