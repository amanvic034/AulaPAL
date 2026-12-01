
double resto = 0;
int cont = 500;

while( cont >= 1)
{
    resto = cont % 2;
    if (resto != 0)
    {
        Console.WriteLine("Os números ímpares são " + cont);
        
    }
    cont--;
}