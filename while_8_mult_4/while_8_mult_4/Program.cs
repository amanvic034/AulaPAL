int cont = 1, resto = 0, qtd = 0;

while (cont <= 750)
{
    resto = cont % 4;

    if ((cont / 4) * 4 == cont) { 
    Console.WriteLine("Os números multiplos de 4 são "+ cont);
        qtd++;
}
    else
    {
        Console.WriteLine("Não são multiplos de 4 ");
    }
}