

double soma = 0;
double  m ;
int[] n = new int[5];

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite um número ");
    n[i] = int.Parse(Console.ReadLine());

   
    

}

for(int i = 0; i < 5; i++)
{
    soma += n[i];
    m = soma / 5;

   
}

Console.WriteLine("A média é: " + m);
