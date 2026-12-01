


int[] valor = new int[15];
int soma = 0;

for (int i = 0; i < 15; i++)
{
    Console.WriteLine("Digite o valor do produto ");
    valor[i] = int.Parse(Console.ReadLine());

    soma = soma + valor[i];
    Console.WriteLine("A soma total dos valores dos produtos são: " + soma);
   
}





