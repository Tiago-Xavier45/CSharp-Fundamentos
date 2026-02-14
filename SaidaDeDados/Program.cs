Console.WriteLine("Saída de dados: Formatação");

//escrevendo na mesma linha
int idade = 25;
string nome = "Tiago";
Console.Write(nome);
Console.Write(" TEM "); 
Console.Write(idade);
Console.Write(" ANOS ");
Console.WriteLine("-----concatenação-------");

//usar concatenação : usando o operador + 
Console.WriteLine(nome + "tem" + idade + "anos");
Console.Write(nome + "tem" + idade + "anos");
Console.WriteLine();
Console.WriteLine("----------interpolação---------");
//usar interpolação de strings : $ -> a interpolação {}
Console.WriteLine($"{nome} tem {idade} anos");

Console.WriteLine("-------place holders------");
//usando placeHolders : usa {} com numeração iniciada em zero
Console.WriteLine("{0} tem {1} anos", nome, idade);
Console.ReadLine();