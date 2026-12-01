
double resto;
int cont = 1;

while (cont <= 700)
{
    resto = cont % 2;
    if (resto != 0)
    {
        Console.WriteLine(cont);
    }
    cont++;
}