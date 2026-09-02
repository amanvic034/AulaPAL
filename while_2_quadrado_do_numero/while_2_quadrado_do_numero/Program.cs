int cont=1, num;
double quadrado;

Console.WriteLine("Digite o número final da repetção ");
num = int.Parse(Console.ReadLine());

while (cont < num)
{
    quadrado = Math.Pow(cont, 2);
    Console.WriteLine("O quadrado dos números é " + quadrado);
    cont++;
}

