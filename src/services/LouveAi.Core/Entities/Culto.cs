using System;

namespace LouveAi.Core.Entities;

public class Culto
{
    public Culto(string descricao, string diaSemana, TimeOnly hora)
    {
        Id = Guid.NewGuid();
        Descricao = descricao;
        DiaSemana = diaSemana;
        Hora = hora;
    }

    public Guid Id { get; set; }
    public string Descricao { get; set; }
    public string DiaSemana { get; set; }
    public TimeOnly Hora { get; set; }
}