using System;

namespace LouveAi.Core.Entities;

public class Escala
{
    public Escala(Guid idSemana, Guid idCulto, DateTime dataHora)
    {
        Id = Guid.NewGuid();
        IdSemana = idSemana;
        IdCulto = idCulto;
        DataHora = dataHora;
    }

    public Guid Id { get; set; }
    public Guid IdSemana { get; set; }
    public Guid IdCulto { get; set; }
    public DateTime DataHora { get; set; }
    public List<EscalaInstrumentoPessoa> InstrumentosConvocados { get; set; } = new();
    public List<DisponibilidadeEscala> Disponibilidades { get; set; } = new();
}