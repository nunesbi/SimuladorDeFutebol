using System;

public class Trava
{
    public string Material { get; set; } = "Aço";
    public string Estado { get; private set; } = "Firme";

    public string SegurarBola()
    {
        Estado = "Defendendo";
        return "A trava ajudou na defesa!";
    }
}
