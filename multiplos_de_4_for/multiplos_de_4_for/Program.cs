// See https://aka.ms/new-console-template for more information
int numero, resto;


for ( int i= 0; i <= 10; i++)
{
    Console.WriteLine("Digite um número ");
    numero = int.Parse(Console.ReadLine());
    resto = numero % 4;
    if (resto == 0)
    {
        Console.WriteLine("Esse número é multiplo de 4 ");
    }
    else
    {
        Console.WriteLine("esse número não é multiplo de 4 ");
    }
}



