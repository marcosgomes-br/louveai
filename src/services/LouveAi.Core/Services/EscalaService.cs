using LouveAi.Core.Entities;
using LouveAi.Core.Enums;

namespace LouveAi.Core.Services;
public class EscalaService
{
    public async Task<Semana> PrepararSemana()
    {
        var indiceDiaSemana = new Dictionary<int, string>()
        {
            { 1, "Segunda-feira" },
            { 2, "Terça-feira" },
            { 3, "Quarta-feira" },
            { 4, "Quinta-feira" },
            { 5, "Sexta-feira" },
            { 6, "Sábado" },
            { 7, "Domingo" }
        };
       
        var semana = new Semana(DateOnly.FromDateTime(DateTime.Now));
        var cultos = new List<Culto>
        {
            new Culto("Culto de Oração", "Terça-feira", TimeOnly.FromTimeSpan(new TimeSpan(19, 30, 00))),
            new Culto("Culto de Ensino", "Quinta-feira", TimeOnly.FromTimeSpan(new TimeSpan(19, 30, 00))),
            new Culto("Culto de Louvor", "Domingo", TimeOnly.FromTimeSpan(new TimeSpan(09, 30, 00))),
            new Culto("Culto de Louvor", "Domingo", TimeOnly.FromTimeSpan(new TimeSpan(19, 00, 00)))
        };
        var instrumentos = new List<Instrumento>
        {
            new Instrumento("Mesa", EnumTipoInstrumento.Mesa),
            new Instrumento("Violão", EnumTipoInstrumento.Cordofone),
            new Instrumento("Teclado", EnumTipoInstrumento.Cordofone),
            new Instrumento("Baixo", EnumTipoInstrumento.Cordofone),
            new Instrumento("Bateria", EnumTipoInstrumento.Percussao),
            new Instrumento("Voz", EnumTipoInstrumento.Vocal)
        };

        foreach (var culto in cultos)
        {
            var dataEscala = semana.Inicio.AddDays(indiceDiaSemana.FirstOrDefault(x => x.Value == culto.DiaSemana).Key);
            var escala = new Escala(semana.Id, culto.Id, dataEscala.ToDateTime(culto.Hora));
            escala.InstrumentosConvocados.AddRange(instrumentos.Select(i => new EscalaInstrumentoPessoa(escala.Id, i.Id, i)));
            semana.Escalas.Add(escala);
        }
        return await Task.FromResult(semana);
    }

    public async Task<DisponibilidadeEscala> RegistrarDisponibilidade(DisponibilidadeEscala disponibilidadeEscala)
    {
        return await Task.FromResult(disponibilidadeEscala);
    }

    public async Task<Semana> MontarEscalas(Semana semana)
    {
        semana.Escalas.ForEach(escala =>
        {
            escala.InstrumentosConvocados.ForEach(instrumentoConvocado =>
            {
                var pessoa = DefinirPessoaInstrumento(semana, escala, instrumentoConvocado.Instrumento);
                instrumentoConvocado.DefinirPessoa(pessoa?.Id);
            });
            //Validar se há pessoas com dupla função na escala
            var pessoasComDuplaFuncao = escala.InstrumentosConvocados
                .GroupBy(i => i.IdPessoa)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
        });

        return await Task.FromResult(semana);
    }

    private Pessoa? DefinirPessoaInstrumento(Semana semana, Escala escala, Instrumento instrumento)
    {
        var candidatos = FiltrarCandidatosHabilitados(escala, instrumento);

        //Se não houver candidatos habilitados para o instrumento, retorna nulo
        if (candidatos.Count == 0)
            return null;
        
        //Filtra os candidatos que estão habilitados apenas naquele instrumento específico
        candidatos = candidatos.Where(c => c.InstrumentosHabilitados.Count == 1).ToList();
        if (candidatos.Count == 1)
            return candidatos.First();

        //Se não houver candidado habilitados apenas naquele instrumento, filtra todos os candidatos novamente
        if(candidatos.Count == 0)
            candidatos = FiltrarCandidatosHabilitados(escala, instrumento);

        //Remove os candidatos que já estão definidos para outro instrumento na mesma escala
        candidatos = candidatos.Where(c => !escala.InstrumentosConvocados.Any(i => i.IdPessoa == c.Id && 
                                                                                   (i.Instrumento.TipoInstrumento == instrumento.TipoInstrumento ||
                                                                                   //QUEM ESTÁ COM INSTRUMENTO DE PERCUSSÃO SÓ PODE FICAR NA MESA COMO OUTRA FUNÇÃO
                                                                                   (i.Instrumento.TipoInstrumento == EnumTipoInstrumento.Percussao &&
                                                                                    instrumento.TipoInstrumento != EnumTipoInstrumento.Mesa)
                                                                                   ))).ToList();

        if(candidatos.Count == 0)
            return null;

        if (candidatos.Count > 1)
            candidatos = DefinirPessoaAnalisandoSemanaAtual(semana, candidatos);

        if (candidatos.Count > 1)
            candidatos = DefinirPessoaAnalisandoUltimaSemana(candidatos);

        return candidatos.FirstOrDefault();        
    }

    private List<Pessoa> FiltrarCandidatosHabilitados(Escala escala, Instrumento instrumento)
    {
        return escala.Disponibilidades
            .Where(d => d.Pessoa.InstrumentosHabilitados.Any(i => i.IdInstrumento == instrumento.Id))
            .Select(d => d.Pessoa)
            .ToList();
    }

    private List<Pessoa> DefinirPessoaAnalisandoSemanaAtual(Semana semana, List<Pessoa> candidatos)
    {
        //Remove todos os candidatos que já estão escalados para a semana atual
        var candidatosNaoConvocados = candidatos.Where(c => !semana.Escalas.Any(e => e.InstrumentosConvocados.Any(i => i.IdPessoa == c.Id))).ToList();

        if(candidatosNaoConvocados.Count == 1)
            return candidatosNaoConvocados;

        //Se ainda houver mais de um candidato, escolher o que tem menos escalas na semana atual
        return candidatos.OrderBy(c => semana.Escalas.Count(e => e.InstrumentosConvocados.Any(i => i.IdPessoa == c.Id))).ToList();
    }

    private List<Pessoa> DefinirPessoaAnalisandoUltimaSemana(List<Pessoa> candidatos)
    {
        //Remove todos os candidatos que já foram escalados para a última semana
        var ultimaSemana = DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
        
        var candidatosNaoConvocados = candidatos.ToList();
        if (candidatosNaoConvocados.Count >= 1)
            return candidatosNaoConvocados;

        return candidatos;
    }

}
