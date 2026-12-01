

//exemplo vetor string

string[] vetor = new string[4];

//para guardar valores

for (int i = 0; i < 4; i++)
{
    Console.WriteLine("Digite a letra da posição " + i + "° do vetor");
    vetor[i] = Console.ReadLine();
}

//para mostrar valores

for (int i = 0; i< 4; i++)
{
    Console.WriteLine("A letra da pçosição " + i + "º é = " + vetor[i]);
}