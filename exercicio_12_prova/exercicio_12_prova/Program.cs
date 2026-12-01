
string nome, sexo;
int cont = 1;

while (cont <= 30)
{
    Console.WriteLine("Digite seu nome ");
    nome = Console.ReadLine();
    Console.WriteLine("Digite seu sexo m/f)");
    sexo = Console.ReadLine();
    if (sexo == "m")
    {
        Console.WriteLine(nome + "Você Precisa fazer o exame ");
    }
    else if (sexo == "f")
    {
        Console.WriteLine("Você não precisa fazer o exame ");
    }
    cont++;
}
       