
//reperção while será de 1 até o número digitado pelo usuário
int cont = 1, num;

Console.ForegroundColor = ConsoleColor.Black;
Console.BackgroundColor = ConsoleColor.Magenta;

Console.WriteLine("Digite o número final da repeção ");
num = int.Parse(Console.ReadLine());

while (cont <= num)
{
    
    Console.WriteLine(cont);
    cont++;
}
