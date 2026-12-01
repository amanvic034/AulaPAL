
int valori, valorfinal, tabu;
Console.WriteLine("Digite o valor inicial da tabuada ");
    valori = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor final ");
    valorfinal = int.Parse(Console.ReadLine());

while(valori < valorfinal)
{
    tabu = valori * valorfinal;
    Console.WriteLine(valori + "*" + valorfinal + "=" + tabu);
    valori++;
}