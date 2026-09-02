
int cont = 100, resto, soma=0;

while ( cont >= 1)
{
    resto = cont % 2;
    if (resto == 0)
    {
        Console.WriteLine(cont);
        soma = soma + cont;
     
    }
    cont--;
}
Console.WriteLine("Os resultados da soma dos números pares são " + soma);