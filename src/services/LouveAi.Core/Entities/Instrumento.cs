using LouveAi.Core.Enums;
using System;

namespace LouveAi.Core.Entities;

public class Instrumento
{
    public Instrumento(string nome,
        EnumTipoInstrumento tipoInstrumento)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        TipoInstrumento = tipoInstrumento;
    }

    public Guid Id { get; }
    public string Nome { get; }
    public EnumTipoInstrumento TipoInstrumento { get; }
}