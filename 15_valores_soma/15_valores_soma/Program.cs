
double soma = 0;
int[] valor = new int[15];

for (int i = 0; i < 15; i++)
{
    Console.WriteLine("Digite o valor de um produto ");
    valor[i] = int.Parse(Console.ReadLine());
}
for(int i = 0;i < 15; i++)
{
    Console.WriteLine("Os valores armazenados são: " + valor[i]);

    soma = soma + valor[i];

    Console.WriteLine("A soma dos valores é: " + soma);
}