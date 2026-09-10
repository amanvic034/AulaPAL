
int cont = 1, anonasci, anoatual, idade = 0;

while (cont <= 4)
{
    Console.WriteLine("Digite seu ano de nascimento ");
    anonasci = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite seu ano atual ");
    anoatual = int.Parse(Console.ReadLine());
     idade = anoatual - anonasci;
    Console.WriteLine("Sua idade é " + idade);
    cont++;
}