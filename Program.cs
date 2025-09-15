// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

Console.WriteLine("Selecciona una opción:");
Console.WriteLine("1 - Saludar");
Console.WriteLine("2 - Mostrar fecha");
Console.WriteLine("3 - Mostrar versión de .NET");
Console.WriteLine("4 - Salir");

string entrada = Console.ReadLine();

switch (entrada)
{
    case "1":
        Console.WriteLine("Hola 👋");
        break;
    case "2":
        Console.WriteLine($"Fecha actual: {DateTime.Now:dd/MM/yyyy}");
        break;
    case "3":
        Console.WriteLine($".NET versión: {Environment.Version}");
        break;
    case "4":
        Console.WriteLine("Saliendo del programa...");
        break;
    default:
        Console.WriteLine("Opción no válida.");
        break;
}