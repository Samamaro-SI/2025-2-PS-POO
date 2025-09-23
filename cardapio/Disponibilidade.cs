public class Disponibilidade
{
    public List <int> Dias { get; set; }
    public TimeSpan HoraInicio  { get; set; }
    public TimeSpan HoraFim  { get; set; }
    public bool DisponibilidadeForaHorario  { get; set; }

    public bool EstaDiponivel ()
    {
        if (DisponibilidadeForaHorario)
            return true;
        var agora = DateTime.Now;
        foreach (var dia in Dias)
        {
            if ((int)agora.DayfWeek != dias)
                continue;

            if (agora.TimeOfDay >= HoraInicio && agora.TimeOfDay <= HoraFim)
                return true;
        }
        return false;
    }
}