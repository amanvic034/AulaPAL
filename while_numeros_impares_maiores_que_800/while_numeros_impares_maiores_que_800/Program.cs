int cont = 800, soma, resto;

resto = cont % 3;
while (cont >= 1)
{

    resto = cont % 3;

    Console.WriteLine(cont);
    cont--;

    if (resto == 0)
    {
        resto = cont % 2;
        
        Console.WriteLine("A soma dos números pares é ");
    }
}