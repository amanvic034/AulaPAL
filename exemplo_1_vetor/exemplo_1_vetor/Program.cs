
//criação do vetor
int[] vt = new int[3];

//para guardar os valores no vetor
for (int i = 0; i <3; i++)
{
    Console.WriteLine("Digite o valor da posição " + i + "° do vetor");
    vt[i] = int.Parse(Console.ReadLine());
}

//par mostrar os valores do vetor
for (int i = 0; i< 3; i++)
{
    Console.WriteLine("O valor da posição " + i + "º do vetor é = " +vt[i]);
}