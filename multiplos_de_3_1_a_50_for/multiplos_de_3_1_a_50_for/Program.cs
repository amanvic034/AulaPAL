double soma = 0;
int resto = 0;
for (int i= 1; i <=50; i++)
{
    resto = i % 3;
    if ( resto == 0)
    {
        soma = i;
       
    }
    else
    {
        Console.WriteLine("Não é possível realizar a soma ");
    }
  
}
Console.WriteLine("O resultado da soma é " + soma);