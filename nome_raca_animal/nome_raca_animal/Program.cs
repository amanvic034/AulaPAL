

string[] nome = new string[5];
string[] raca = new string[5];

for(int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite o nome de um animal ");
    nome[i] = Console.ReadLine();

    Console.WriteLine("Digite a raça desse animal ");
    raca[i] = Console.ReadLine();
}

for(int i = 0;i < 5;i++)
{
    Console.WriteLine("O nome do anumal é: " + nome[i]);

    Console.WriteLine("A raça do animal é: " + raca[i]);
}