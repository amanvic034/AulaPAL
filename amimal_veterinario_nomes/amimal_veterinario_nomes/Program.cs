

string[] animal = new string[10];
string[] Nveterinario = new string[10];


for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Digite o nome do animal ");
    animal[i] = Console.ReadLine();

    Console.WriteLine("Digite o nome do veterinário ");
    Nveterinario[i] = Console.ReadLine();
}

for(int i = 0;i < 10; i++)
{
    Console.WriteLine("O nome do animal é: " +  animal[i]);

    Console.WriteLine("O nome do veterinário é: " +  Nveterinario[i]);
}