int cont = 0;

Console.WriteLine("Digite um número ");
cont = int.Parse(Console.ReadLine());

while (cont >= 0)
{

    Console.WriteLine(cont--);
}
