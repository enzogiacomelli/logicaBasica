decimal calculaJuros(decimal juros, decimal tempo)
{
    decimal jurosFinal = (1 + juros / 100);
    decimal a = jurosFinal;

    for(int i = 1; i < tempo; i++)
    {
        jurosFinal = jurosFinal * a;
    }
    return jurosFinal;
}



decimal m = 0; //montante(resultado)
decimal c = 100; //capital inicial
decimal i = 5; //taxa de juros aplicada
decimal t = 12; //tempo(duração do investimento)

m = c * calculaJuros(i, t);


Console.WriteLine(calculaJuros(i, t).ToString());

Console.WriteLine(m.ToString());

Console.ReadLine();
