// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

// Programa sencillo que utiliza sentencia if-else para determinar si un número es positivo, negativo o cero.

Console.WriteLine("Introduce un número:");
string? input = Console.ReadLine();

if (int.TryParse(input, out int numero))
{
    if (numero > 0)
    {
        Console.WriteLine("El número es positivo.");
    }
    else if (numero < 0)
    {
        Console.WriteLine("El número es negativo.");
    }
    else
    {
        Console.WriteLine("El número es cero.");
    }
}
else
{
    Console.WriteLine("Entrada no válida. Por favor, introduce un número entero.");
}
