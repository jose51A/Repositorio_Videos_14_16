// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

var numeroSecreto = 7;
var seguirJugando = true;

Console.WriteLine("¡Adivina el número secreto entre 1 y 10!");
do
{
    Console.Write("Escribe tu intento (o 'salir' para terminar): ");
    var entrada = Console.ReadLine();

    switch (entrada)
    {
        case "salir":
            seguirJugando = false;
            Console.WriteLine("Gracias por participar");
            break;
        default:
            int intento;
            if (int.TryParse(entrada, out intento))
            {
                while (intento != numeroSecreto)
                {
                    if (intento < numeroSecreto)
                        Console.WriteLine("Demasiado bajo.");
                    else
                        Console.WriteLine("Demasiado alto.");
                    break;
                }
                if (intento == numeroSecreto)
                {
                    Console.WriteLine("¡Correcto! Has adivinado el número.");
                    seguirJugando = false;
                }
            }
            else
            {
                Console.WriteLine("Entrada no válida.");
            }
            break;
    }
} while (seguirJugando);
