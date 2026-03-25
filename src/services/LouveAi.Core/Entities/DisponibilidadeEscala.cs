namespace LouveAi.Core.Entities;
public class DisponibilidadeEscala
{
    public DisponibilidadeEscala(Guid idEscala, Guid idPessoa)
    {
        IdEscala = idEscala;
        IdPessoa = idPessoa;
    }

    public Guid IdEscala { get; }
    public Guid IdPessoa { get; }

    public Pessoa Pessoa { get; set; }
}
