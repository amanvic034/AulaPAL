
double resto = 0;
int[] n = new int[20];

for (int i = 0; i < 20; i++)
{
    Console.WriteLine("Digite um número ");
    n[i] = int.Parse(Console.ReadLine());

   

  
}


for (int i = 0; i < 20; i++)
{


    resto = n[i] % 5;

    if (resto == 0)
    {
        Console.WriteLine("Os multiplos de 5 são: " + n[i]);
    }
}