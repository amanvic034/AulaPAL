int cont = 1, ptotal = 0;
string q1, q2, q3;

while (cont <= 30)
{
    Console.WriteLine("Aluno " + cont);


    Console.WriteLine("Resposta da questão 1: ");
    q1 = Console.ReadLine();

    Console.WriteLine("Resposta da questão 2: ");
    q2 = Console.ReadLine();

    Console.WriteLine("Resposta da questão 3 ");
    q3 = Console.ReadLine();

    if (q1 == "A" || q1 == "c")
    {
        ptotal++;
    }
    else if (q2 == "C" || q2 == "c")
    {
        ptotal++;
    }
    else if (q3 == "D" || q3 == "d")
    {
        ptotal++;
    }
    cont++;
}
Console.WriteLine("Pontuação total: " + ptotal);