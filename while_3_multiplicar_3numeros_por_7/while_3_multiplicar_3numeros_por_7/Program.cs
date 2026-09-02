int cont = 1, valor, resultado;

while (cont <= 3)
{ 
    Console.WriteLine("Digite um valor ");
    valor = int.Parse(Console.ReadLine());

    resultado = valor * 7;
    Console.WriteLine("O resultado da multiplicação por 7 é " + resultado);
    cont++;
}