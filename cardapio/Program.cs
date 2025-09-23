// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
{
    var TodosDias = new List<int>
    {
        (int)DayOfWeek.Sunday,
        (int)DayOfWeek.Monday,
        (int)DayOfWeek.Tuesday,
        (int)DayOfWeek.Wednesday,
        (int)DayOfWeek.Thursday,
        (int)DayOfWeek.Friday,
        (int)DayOfWeek.Saturday
    },
    HoraInicio = new TimeSpan (0, 0, 0),
    HoraFim = new TimeSpan (23, 30, 59)
};
Console.WriteLine("Todos os dias: {0}",  TodosDias.EstaDiponivel());

