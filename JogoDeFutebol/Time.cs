using System;

public class Time
{
    public string Nome { get; set; }
    public Atacante AtacantePrincipal { get; set; }
    public Goleiro GoleiroPrincipal { get; set; }
    public Tecnico TecnicoTime { get; set; }

    public Time(string nome, Atacante atacante, Goleiro goleiro, Tecnico tecnico)
    {
        Nome = nome;
        AtacantePrincipal = atacante;
        GoleiroPrincipal = goleiro;
        TecnicoTime = tecnico;
    }
}
