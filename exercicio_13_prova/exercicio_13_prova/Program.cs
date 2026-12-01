
int cont = 1;
double resto;

while (cont <= 400)
{
    resto = cont % 2;
    if ( resto == 0)
    {
        Console.WriteLine("O número par é " + cont);
    }
    cont++;
}