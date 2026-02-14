Console.WriteLine("## Interferência Tipos (var)##\n");

var idade = 25;
var nome = "Maria";
var salario = 2500.00m;

Console.WriteLine($"{nome} tem {idade} anoe e ganha {salario.ToString("c")}");

//limitações do var

var salario = null;
var titulo;
var salario, imposto, total;

//não posso mudar o tipo apos inicializar
var num = 10;
num = num + 20;
num = "teste";

Console.ReadKey();

class teste
{
    public void MeuMetodo()
    {
        Console.WriteLine("Meu Metodo");
    }
}

