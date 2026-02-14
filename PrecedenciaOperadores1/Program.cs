Console.WriteLine("## Precedência de Operadores ##\n");

int x = (10 - 2) * 3;
int y = 10 - 2 * 3;

Console.WriteLine(x);
Console.WriteLine(y);

//bool b = !(9 != 8) && (5 >= 7 || 8 >= 6);
//Console.WriteLine(b);

//ordem de prcedência exemplo
int a = 5;
int b = 6;
int c = 4;

int r = --a * b - ++c;
Console.WriteLine(r);


Console.ReadKey();