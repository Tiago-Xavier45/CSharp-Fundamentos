Console.WriteLine("## Constantes ##\n");

//const int ANO = 12;
//const int MES = 30, SEMANA = 7, QUINZENA = 15;

//const int MESES_ANO = 12;
//const int DIAS_ANO = 365;

//const float DIAS_POR_MES = (float)DIAS_ANO / (float)MESES_ANO;

//Console.WriteLine(DIAS_POR_MES);


double raio, perimetro, area;

const double PI = 3.14;
Console.WriteLine("Informe o raio do circulo");
raio = Convert.ToDouble(Console.ReadLine());

perimetro = 2 * PI * raio;
area = PI * raio * raio;

//outra forma de se fazer
//perimetro = 2 * Math.PI * raio;
//area = Math.PI * Math.Pow(raio,2); --> aqui no Math.Pow ele eleva o "raio" ao quadrado para n ter que escrever os 2 vezes.

Console.WriteLine($"Perimetro = {perimetro}");
Console.WriteLine($"Área = {area}");

Console.ReadKey();