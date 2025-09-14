using System;

class CalculadoraDeEdad
{
    static void Main(string[] args)
    {
        // Solicitar el nombre del usuario
        Console.Write("Por favor, ingresa tu nombre: ");
        string nombreCompletoUsuario = Console.ReadLine();

        // Solicitar el año de nacimiento
        Console.Write("Por favor, ingresa tu año de nacimiento: ");
        string entradaAnioNacimiento = Console.ReadLine();

        // Convertir la entrada a número entero
        int anioNacimientoUsuario = Convert.ToInt32(entradaAnioNacimiento);

        // Definir el año actual (puede cambiarse fácilmente)
        int anioActual = 2025;

        // Calcular la edad
        int edadUsuario = anioActual - anioNacimientoUsuario;

        // Mostrar mensaje personalizado
        Console.WriteLine($"Hola {nombreCompletoUsuario}, tienes {edadUsuario} años.");
    }
}