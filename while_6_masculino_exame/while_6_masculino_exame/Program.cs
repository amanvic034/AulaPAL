
int  cont = 1;
string nome, sexo;

while (cont <= 15)
{
    Console.WriteLine("Digite seu nome ");
    nome = (Console.ReadLine());
    Console.WriteLine("Digite m para masculino e f para feminino ");
    sexo = Console.ReadLine();

    if (sexo == "m")
    {
        Console.WriteLine("Seu nome é " + nome);
        Console.WriteLine("É necessário fazer o exame ");
    }
    else if (sexo == "f")
    {
        Console.WriteLine("Seu nome é " + nome);
        Console.WriteLine("Não é necessário fazer o exame ");
    }
    else
    {
        Console.WriteLine("O sexo foi digitado incorretamente ");
    }
    cont++;   
}
