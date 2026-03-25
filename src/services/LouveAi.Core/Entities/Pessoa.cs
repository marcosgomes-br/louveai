using System;

namespace LouveAi.Core.Entities;

public class Pessoa
{
    public Pessoa(Guid id, string nome, string whatsapp)
    {
        Id = id;
        Nome = nome;
        Whatsapp = whatsapp;
    }

    public Guid Id { get; }
    public string Nome { get; }
    public string Whatsapp { get; }
    public List<PessoaInstrumento> InstrumentosHabilitados { get; set; } = new();
}