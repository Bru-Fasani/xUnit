using Calculadora.Services;

CalculadoraImp c = new CalculadoraImp();

int x = 5;
int y = 5;

Console.WriteLine($"{x} + {y} = {c.Somar(x,y)}");