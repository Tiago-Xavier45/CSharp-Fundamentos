Console.WriteLine("## Operadored de incremento e decremento ##\n");

//int x = 10;
//x++;
//Console.WriteLine(x);

int x = 0;
Console.WriteLine($"x = {x}");

//pós-incremento -> primeiro resolve depois incrementa
int resultado1 = x++ + 10;

Console.WriteLine($"Pós incremento ===>{resultado1}");
Console.WriteLine($"valor de x ===>{x}\n");

//pré-incremento -> primeiro incrementa depois resolve
int y = 0;
int resultado2 = ++y + 10;

Console.WriteLine($"Pré incremento ===>{resultado2}");
Console.WriteLine($"valor de x ===>{y}\n");

Console.ReadKey();