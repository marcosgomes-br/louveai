using LouveAi.Core.Entities;
using LouveAi.Core.Services;
using System.Text.Json;

namespace LouveAi.Tests.Unit;

public class EscalaServiceTests
{
    private readonly EscalaService _escalaService;
    public EscalaServiceTests()
    {
        _escalaService = new EscalaService();
    }
    [Fact]
    public async Task MontarEscalaSemana_Success()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new Pessoa(Guid.NewGuid(), "João", "319999999"),
            new Pessoa(Guid.NewGuid(), "Maria", "319888888"),
            new Pessoa(Guid.NewGuid(), "Pedro", "319777777"),
            new Pessoa(Guid.NewGuid(), "Ana", "319666666"),
            new Pessoa(Guid.NewGuid(), "Lucas", "319555555"),
            new Pessoa(Guid.NewGuid(), "David", "319444444"),
            new Pessoa(Guid.NewGuid(), "Sara", "319333333"),
            new Pessoa(Guid.NewGuid(), "Julia", "319222222"),
            new Pessoa(Guid.NewGuid(), "Carlos", "319111111"),
            new Pessoa(Guid.NewGuid(), "Fernanda", "319000000"),
            new Pessoa(Guid.NewGuid(), "Roberto", "318888888"),
            new Pessoa(Guid.NewGuid(), "Patricia", "318777777"),
            new Pessoa(Guid.NewGuid(), "Ricardo", "318666666"),
            new Pessoa(Guid.NewGuid(), "Camila", "318555555"),
            new Pessoa(Guid.NewGuid(), "Eduardo", "318444444"),
            new Pessoa(Guid.NewGuid(), "Isabela", "318333333"),
            new Pessoa(Guid.NewGuid(), "Gabriel", "318222222"),
            new Pessoa(Guid.NewGuid(), "Larissa", "318111111"),
            new Pessoa(Guid.NewGuid(), "Thiago", "318000000"),
            new Pessoa(Guid.NewGuid(), "Aline", "317999999")
        };

        // Action
        var semana = await _escalaService.PrepararSemana();

        var instrumentos = semana.Escalas.First().InstrumentosConvocados.Select(i => i.Instrumento).ToList();

        //Todas as pessoas estão habilitadas a tocar todos os instrumentos, e todas as pessoas estão disponiveis para tocar em todas as escalas
        foreach (var pessoa in pessoas)
        {
            var instrumentosHabilitados = instrumentos.Select(x => new PessoaInstrumento(pessoa.Id, x.Id)).ToList();
            pessoa.InstrumentosHabilitados.AddRange(instrumentosHabilitados);
            semana.Escalas.ForEach(escala =>
            {
                var disponibilidade = new DisponibilidadeEscala(escala.Id, pessoa.Id);
                disponibilidade.Pessoa = pessoa;
                escala.Disponibilidades.Add(disponibilidade);
            });
        }

        var semanaPreenchida = await _escalaService.MontarEscalas(semana);

        // Assert

        Assert.NotNull(semanaPreenchida);
        Assert.False(semanaPreenchida.Escalas.Any(x => x.InstrumentosConvocados.Any(i => i.IdPessoa == null)), "Todas as escalas devem ter pessoas definidas para os instrumentos convocados.");
        //Ninguém pode tocar mais de um instrumento na mesma escala
        foreach (var escala in semanaPreenchida.Escalas)
        {
            var pessoasConvocadas = escala.InstrumentosConvocados.Select(i => i.IdPessoa).Where(id => id.HasValue).ToList();
            Assert.Equal(pessoasConvocadas.Count, pessoasConvocadas.Distinct().Count());
        }
        var json = semanaPreenchida.Escalas.Select(x => new
        {
            CodigoSemana = semanaPreenchida.Codigo,
            Hora = x.DataHora,
            Convocacoes = x.InstrumentosConvocados.Select(x => new
            {
                Instrumento = x.Instrumento.Nome,
                Pessoa = pessoas.First(p => p.Id == x.IdPessoa).Nome
            }).ToList()
        }).ToList();
        var str = JsonSerializer.Serialize(json);
        Console.WriteLine(str);
    }

    [Fact]
    public async Task MontarEscalaSemana_Success2()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new Pessoa(Guid.NewGuid(), "João", "319999999"),
            new Pessoa(Guid.NewGuid(), "Maria", "319888888"),
            new Pessoa(Guid.NewGuid(), "Pedro", "319777777"),
            new Pessoa(Guid.NewGuid(), "Ana", "319666666"),
            new Pessoa(Guid.NewGuid(), "Lucas", "319555555"),
            new Pessoa(Guid.NewGuid(), "David", "319444444"),
            new Pessoa(Guid.NewGuid(), "Sara", "319333333"),
            new Pessoa(Guid.NewGuid(), "Julia", "319222222"),
            new Pessoa(Guid.NewGuid(), "Carlos", "319111111"),
            new Pessoa(Guid.NewGuid(), "Fernanda", "319000000"),
            new Pessoa(Guid.NewGuid(), "Roberto", "318888888"),
            new Pessoa(Guid.NewGuid(), "Patricia", "318777777"),
            new Pessoa(Guid.NewGuid(), "Ricardo", "318666666"),
            new Pessoa(Guid.NewGuid(), "Camila", "318555555"),
            new Pessoa(Guid.NewGuid(), "Eduardo", "318444444"),
            new Pessoa(Guid.NewGuid(), "Isabela", "318333333"),
            new Pessoa(Guid.NewGuid(), "Gabriel", "318222222"),
            new Pessoa(Guid.NewGuid(), "Larissa", "318111111"),
            new Pessoa(Guid.NewGuid(), "Thiago", "318000000"),
            new Pessoa(Guid.NewGuid(), "Aline", "317999999")
        };

        // Action
        var semana = await _escalaService.PrepararSemana();

        var instrumentos = semana.Escalas.First().InstrumentosConvocados.Select(i => i.Instrumento).ToList();

        //O primeiro poderá tocar tudo, o segundo, tudo -1, terceiro, tudo -2, e assim por diante
        foreach (var pessoa in pessoas)
        {
            var pessoasComInstrumentos = pessoas.Count(x => x.InstrumentosHabilitados.Any());
            if (pessoasComInstrumentos < instrumentos.Count)
            {
                var instrumentosHabilitados = instrumentos.Skip(pessoasComInstrumentos).Take(instrumentos.Count).Select(x => new PessoaInstrumento(pessoa.Id, x.Id)).ToList();
                pessoa.InstrumentosHabilitados.AddRange(instrumentosHabilitados);
            }
            else
            {
                Random random = new Random();
                int indiceAleatorio = random.Next(instrumentos.Count);
                pessoa.InstrumentosHabilitados.Add(new PessoaInstrumento(pessoa.Id, instrumentos[indiceAleatorio].Id));
                indiceAleatorio = random.Next(instrumentos.Count);
                pessoa.InstrumentosHabilitados.Add(new PessoaInstrumento(pessoa.Id, instrumentos[indiceAleatorio].Id));
            }
            semana.Escalas.ForEach(escala =>
            {
                var disponibilidade = new DisponibilidadeEscala(escala.Id, pessoa.Id);
                disponibilidade.Pessoa = pessoa;
                escala.Disponibilidades.Add(disponibilidade);
            });
        }

        var semanaPreenchida = await _escalaService.MontarEscalas(semana);

        // Assert

        Assert.NotNull(semanaPreenchida);
        Assert.False(semanaPreenchida.Escalas.Any(x => x.InstrumentosConvocados.Any(i => i.IdPessoa == null)), "Todas as escalas devem ter pessoas definidas para os instrumentos convocados.");
        var json = semanaPreenchida.Escalas.Select(x => new
        {
            CodigoSemana = semanaPreenchida.Codigo,
            Hora = x.DataHora,
            Convocacoes = x.InstrumentosConvocados.Select(x => new
            {
                Instrumento = x.Instrumento.Nome,
                Pessoa = pessoas.FirstOrDefault(p => p.Id == x.IdPessoa)?.Nome
            }).ToList(),
            Disponibilidades = x.Disponibilidades.Select(d => new
            {
                Pessoa = d.Pessoa.Nome,
                Instrumentos = d.Pessoa.InstrumentosHabilitados.Select(i => x.InstrumentosConvocados.First(ic => ic.IdInstrumento == i.IdInstrumento).Instrumento.Nome).ToList()
            }).ToList()
        }).ToList();
        var str = JsonSerializer.Serialize(json);
        Console.WriteLine(str);
    }

    [Fact]
    public async Task MontarEscalaSemana_AlgunsInstrumentosIndisponiveis()
    {
        // Arrange
        var pessoas = new List<Pessoa>
        {
            new Pessoa(Guid.NewGuid(), "João", "319999999"),
            new Pessoa(Guid.NewGuid(), "Maria", "319888888"),
            new Pessoa(Guid.NewGuid(), "Pedro", "319777777"),
            new Pessoa(Guid.NewGuid(), "Ana", "319666666"),
            new Pessoa(Guid.NewGuid(), "Lucas", "319555555"),
            new Pessoa(Guid.NewGuid(), "David", "319444444"),
            new Pessoa(Guid.NewGuid(), "Sara", "319333333"),
            new Pessoa(Guid.NewGuid(), "Julia", "319222222"),
            new Pessoa(Guid.NewGuid(), "Carlos", "319111111"),
            new Pessoa(Guid.NewGuid(), "Fernanda", "319000000")
        };

        var semana = await _escalaService.PrepararSemana();
        var instrumentos = semana.Escalas.First().InstrumentosConvocados.Select(i => i.Instrumento).ToList();

        // Cada pessoa só pode tocar 2 instrumentos, de forma que não haja sobreposição total
        for (int i = 0; i < pessoas.Count; i++)
        {
            var pessoa = pessoas[i];
            // Distribui os instrumentos de forma circular
            var idx1 = i % instrumentos.Count;
            var idx2 = (i + 1) % instrumentos.Count;
            pessoa.InstrumentosHabilitados.Add(new PessoaInstrumento(pessoa.Id, instrumentos[idx1].Id));
            pessoa.InstrumentosHabilitados.Add(new PessoaInstrumento(pessoa.Id, instrumentos[idx2].Id));
        }

        // Para cada escala, todos disponíveis, mas em algumas escalas, alguns instrumentos não terão ninguém disponível
        for (int i = 0; i < semana.Escalas.Count; i++)
        {
            var escala = semana.Escalas[i];
            foreach (var pessoa in pessoas)
            {
                var disponibilidade = new DisponibilidadeEscala(escala.Id, pessoa.Id);
                disponibilidade.Pessoa = pessoa;
                escala.Disponibilidades.Add(disponibilidade);
            }

            // Simular indisponibilidade: na escala de índice par, os dois primeiros instrumentos não terão ninguém disponível
            if (i % 2 == 0)
            {
                var indisponiveis = escala.InstrumentosConvocados.Take(2).Select(ic => ic.Instrumento.Id).ToList();
                escala.Disponibilidades.RemoveAll(d =>
                    d.Pessoa.InstrumentosHabilitados.Any(pi => indisponiveis.Contains(pi.IdInstrumento))
                );
            }
        }

        var semanaPreenchida = await _escalaService.MontarEscalas(semana);

        // Assert
        Assert.NotNull(semanaPreenchida);
        Assert.True(semanaPreenchida.Escalas.Any(x => x.InstrumentosConvocados.Any(i => i.IdPessoa == null)), "Algumas escalas devem ter instrumentos sem pessoas definidas.");
        Assert.True(semanaPreenchida.Escalas.Any(x => x.InstrumentosConvocados.Any(i => i.IdPessoa != null)), "A escala deve ter ao menos um instrumento");
    }
}