using System;

public class Juiz
{
    public string Nome { get; set; }

    public Juiz(string nome)
    {
        Nome = nome;
    }

    public string ApitarInicio(Time t1, Time t2)
    {
        return $"{Nome} apita o início da partida entre {t1.Nome} e {t2.Nome}!";
    }

    public string ApitarFim()
    {
        return $"{Nome} apita o fim do jogo!";
    }
}
