

string[] nomeM = new string[1];
string[] nomeP = new string[5];

for  (int i = 0; i < 1; i++)
{
    Console.WriteLine("Digite o nome do médico ");
    nomeM[i] = Console.ReadLine();
}

for (int i = 0; i < 5; i++)
{
    Console.WriteLine("Digite o nome do paciente ");
    nomeP[i] = Console.ReadLine();

    Console.WriteLine("O médico se chama: " +  nomeM[i] + " e o paciente se chama: " + nomeP);
}