using System;

public class Goleiro
{
    public string Nome { get; set; }
    private Trava trava; 

    public Goleiro(string nome)
    {
        Nome = nome;
        trava = new Trava(); 
    }

    public string Defender(Bola bola)
    {
        if (bola.EmMovimento)
        {
            bola.Parar();
            return $"{Nome} defendeu! {trava.SegurarBola()}";
        }
        else
        {
            return $"{Nome} está atento, mas a bola está parada.";
        }
    }
}
