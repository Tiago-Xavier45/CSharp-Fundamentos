Console.WriteLine("## Conversão de Tipos ##\n");

int valorInt = 123;
double valorDouble = 12.45;
decimal valorDecimal = 12.45896m;

string s1 = valorInt.ToString();
string s2 = valorDouble.ToString();
string s3 = valorDecimal.ToString();

Console.WriteLine(s1);
Console.WriteLine(s2);
Console.WriteLine(s3);

int ValorInt = 10;
double ValorDouble = 5.35;
bool ValorBoolean = false;
Console.WriteLine(Convert.ToString(ValorInt));
Console.WriteLine(Convert.ToDouble(ValorInt));
Console.WriteLine(Convert.ToInt32(ValorDouble));
Console.WriteLine(Convert.ToString(ValorBoolean));

int VarInt = 10000;
Console.WriteLine(Convert.ToByte(VarInt))
    ;
Console.ReadLine();