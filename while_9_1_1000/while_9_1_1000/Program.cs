
int cont = 1, soma = 0;

while (cont <= 1000)
{
    soma = soma + cont;
    Console.WriteLine("Número " + cont + " --> Resultado: " + soma);
    cont++;
}
Console.WriteLine("A soma total dos números é " + soma);