string sexo;
double altura=0, qtd=0;
for (int i = 1; i <= 4; i++)
{
    Console.WriteLine("Digite m se você é um homem e f se você é uma mulher ");
    sexo = Console.ReadLine();
    Console.WriteLine("Digite sua altura ");
    altura = double.Parse(Console.ReadLine());
    if (sexo == "f")
    {
        Console.WriteLine("A altura desta mulher é " + altura);

    }
    else if (sexo == "m")
    {
        qtd++;
    }

}
Console.WriteLine("A quandidade de homens é " + qtd);
