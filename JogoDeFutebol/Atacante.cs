using System;

public class Atacante
{
    public string Nome { get; set; }

    public Atacante(string nome)
    {
        Nome = nome;
    }

    public string Chutar(Bola bola)
    {
        return $"{Nome} correu e chutou! {bola.Chutar()}";
    }
}
