

int[] vetor = new int[12];
string espo;

for (int i = 0; i  < 12; i++)
{
    Console.WriteLine("Digite uma modalidade de esporte ");
    espo = Console.ReadLine();

    if (espo == "volei")
    {
        Console.WriteLine("Este esporte é válido ");
    }
    if (espo == "futsal")
    {
        Console.WriteLine("Este esporte é válido ");
    }
    if (espo == "futebol")
    {
        Console.WriteLine("Este esporete é válido ");
    }
    if (espo == "basquete")
    {
        Console.WriteLine("Este esporte é válido" );
    }
    if (espo == "tenis")
    {
        Console.WriteLine("Este esporte é válido ");
    }
   


    Console.WriteLine("As modalidades de esporte selecionadas foram " + espo);
}

