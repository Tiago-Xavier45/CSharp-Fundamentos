Console.WriteLine("Hello, World!");

DateTime dataAtual = DateTime.Now;
Console.WriteLine(dataAtual);

//extrair info data atual
Console.WriteLine(dataAtual.Year);

//criar data especifica usa formato: aaaa, mm, dd
DateTime dataHoje = new DateTime(2028, 05, 21);
Console.WriteLine(dataHoje);

//definir horas
DateTime dataHoraHoje = new DateTime(2028, 05, 21, 15, 26, 59);
Console.WriteLine(dataHoraHoje);

Console.ReadKey();