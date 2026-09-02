

int cont = 1, anoatual, nasci, idade;

Console.WriteLine("Digite o ano atual ");
 anoatual = int.Parse(Console.ReadLine());
while (cont <= 5)
{
    Console.WriteLine("Digite o seu ano de nascimento ");
    nasci = int.Parse(Console.ReadLine());
    idade = anoatual - nasci;
    Console.WriteLine("A sua idade é " + idade);
    cont++;


}