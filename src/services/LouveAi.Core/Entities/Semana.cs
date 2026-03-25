using System.Globalization;

namespace LouveAi.Core.Entities;

public class Semana
{
    public Semana(DateOnly inicio)
    {
        CultureInfo cultura = CultureInfo.CurrentCulture;
        Calendar calendario = cultura.Calendar;
        int numeroSemana = calendario.GetWeekOfYear(
            inicio.ToDateTime(TimeOnly.MinValue),
            CalendarWeekRule.FirstFourDayWeek,
            DayOfWeek.Monday
        );
        Id = Guid.NewGuid();
        Codigo = DateTime.Now.ToString("yyyyMM") + $".{numeroSemana}";
        Inicio = inicio;
    }
    public Guid Id { get; }
    public string Codigo { get; }
    public DateOnly Inicio { get; }
    public List<Escala> Escalas { get; set; } = new();
}