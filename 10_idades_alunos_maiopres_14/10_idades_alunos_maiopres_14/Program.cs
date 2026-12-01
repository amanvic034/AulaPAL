

int[] idade = new int[10];

for (int i = 0; i < 10; i++)
{
    Console.WriteLine("Digite sua idade ");
    idade[i] = int.Parse(Console.ReadLine());

    if (idade[i] > 14)
    {
        Console.WriteLine("As idades dos alunos com mais de 14 anos são: " + idade[i]);
    }
}
