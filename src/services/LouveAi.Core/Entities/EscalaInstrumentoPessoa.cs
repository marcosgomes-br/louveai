
namespace LouveAi.Core.Entities;

public class EscalaInstrumentoPessoa
{
    public EscalaInstrumentoPessoa(Guid idEscala, Guid idInstrumento, Instrumento instrumento)
    {
        IdEscala = idEscala;
        IdInstrumento = idInstrumento;
        Instrumento = instrumento;
    }

    public Guid IdEscala { get; }
    public Guid IdInstrumento { get; }
    public Guid? IdPessoa { get; private set; }
    public Instrumento Instrumento { get; }
    public void DefinirPessoa(Guid? idPessoa)
    {
        IdPessoa = idPessoa;
    }
}