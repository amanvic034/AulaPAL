string al1, al2, al3, al4, al5;
double nt1al1, nt2al1, media1;
int cont = 1;

while (cont <= 5)
{
    Console.WriteLine("Digite seu nome ");
    al1 = (Console.ReadLine());
    Console.WriteLine("Digite sua primeira nota ");
    nt1al1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite sua segunda nota ");
    nt2al1 = double.Parse(Console.ReadLine());
    media1 = (nt1al1 + nt2al1) / 2;
    Console.WriteLine("Sua média é " + media1);

    cont++;
}