
string texto = "asa";
char[] reverso = new char[texto.Length];


for (int i = 0, j = texto.Length - 1; i < texto.Length; i++, j--)
{
    reverso[i] = texto[j];
}

string resultado = new string(reverso);

Console.WriteLine(texto);
Console.WriteLine(resultado);


if (resultado == texto)
{
    Console.WriteLine("\nÉ palindromo");
}
else if(resultado != texto)
{
    Console.WriteLine("\nNão é palindromo");
}

Console.ReadLine();