// See https://aka.ms/new-console-template for more information

int numero;
double qtd = 0, qtdn = 0;
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite " + i + " ° múmero ");
    numero = int.Parse(Console.ReadLine());
    if (numero > 0)
    {
        qtd++;
        Console.WriteLine("A quantidade de números positivos são " +qtd);
    }
    else if ( numero < 0)
    {
        qtdn++;
        Console.WriteLine("A quantidade de números negativos são " + qtdn);
    }
}




