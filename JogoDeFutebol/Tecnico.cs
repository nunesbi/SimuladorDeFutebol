using System;

public class Tecnico
{
    public string Nome { get; set; }

    public Tecnico(string nome)
    {
        Nome = nome;
    }

    public string OrientarTime()
    {
        return $"{Nome}: Vamos atacar com tudo e marcar forte!";
    }
}
