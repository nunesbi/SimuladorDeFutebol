using System;

public class Bola
{
    public string Cor { get; set; } = "Branca";
    public bool EmMovimento { get; private set; }

    public string Chutar()
    {
        EmMovimento = true;
        return "A bola foi chutada e está em movimento!";
    }

    public string Parar()
    {
        EmMovimento = false;
        return "A bola parou.";
    }
}
