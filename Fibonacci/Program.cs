// fazer um programa que retorne a sequencia fibonacci até o n-ésimo termo, onde n é fornecido pelo usuário.


Console.WriteLine("Informe o termo para retornar a sequência fibonacci: ");
int n = Convert.ToInt32(Console.ReadLine());
Console.Clear();

int anterior = 1;
int anteanterior = 0;
string resposta = "";

for (int i = 0; i < n; i++)
{
    if(i <= 1)
    {
        resposta += "0, 1, ";
        i++;
    }
    if(i > 1)
    {
        int soma = anterior + anteanterior;
        resposta += soma + ", ";
        anteanterior = anterior;
        anterior = soma;
    }
}

Console.WriteLine(resposta);
Console.ReadLine();