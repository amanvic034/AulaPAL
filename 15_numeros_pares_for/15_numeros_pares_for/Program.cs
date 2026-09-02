// See https://aka.ms/new-console-template for more information
int numero =0, resto, qtd=0;
for (int i = 0; i <= 15; i++)
{
    Console.WriteLine("Digite um número ");
    numero = int.Parse(Console.ReadLine());
    resto = numero % 2;

    if (resto == 0)
    {
        qtd++;
        Console.WriteLine(numero + " Esse número é par ");
    }
    else
    {
        Console.WriteLine(numero + " Esse número não é par ");
    }
}
Console.WriteLine("A quantidade de números pares são" +qtd);




