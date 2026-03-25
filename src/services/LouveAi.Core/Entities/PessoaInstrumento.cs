namespace LouveAi.Core.Entities;

public class PessoaInstrumento
{
    public PessoaInstrumento(Guid idPessoa, Guid idInstrumento)
    {
        IdPessoa = idPessoa;
        IdInstrumento = idInstrumento;
    }

    public Guid IdPessoa { get; set; }
    public Guid IdInstrumento { get; set; }
}