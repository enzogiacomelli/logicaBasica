//receber uma string e informar se é palindromo ou não

//asa   ovo    reviver 

bool repeat = true;

bool verificaPalindromo(string texto)
{
    for (int i = texto.Length - 1, j = 0; i >= 0; i--, j++)
    {
        if (texto[i] != texto[j])
            return false;
    }
    return true;
}

while (repeat)
{
    Console.Clear();
    Console.WriteLine("Informe uma palavra");

    string palavra = Console.ReadLine().ToLower();

    if (verificaPalindromo(palavra))
        Console.WriteLine(palavra + " é um palíndromo.");
    else
        Console.WriteLine(palavra + " não é um palíndromo.");

    Console.WriteLine("\nContinuar? S/N");
    string continuar = Console.ReadLine().ToLower();

    if (continuar == "n")
    {
        repeat = false;
    }
}


