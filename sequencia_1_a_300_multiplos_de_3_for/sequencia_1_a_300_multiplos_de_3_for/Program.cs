// See https://aka.ms/new-console-template for more information
int resto, numero;
for(int i = 1; i <= 300; i++)
{
   
    resto = i % 3;
    if ( resto == 0)
    {
       
        Console.WriteLine(i+" Esse número é multiplo de 3 ");
    }
    else
    {
        Console.WriteLine(i+"Esse número não é multiplo de 3 ");
    }
  
}

