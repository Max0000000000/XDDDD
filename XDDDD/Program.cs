using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] palabras = { "computadora", "programacion", "ahorcado", "teclado", "pantalla" };
        Random random = new Random();
        string palabraSecreta = palabras[random.Next(palabras.Length)];

        HashSet<char> letrasAdivinadas = new HashSet<char>();
        int intentosRestantes = 6;
        bool palabraAdivinada = false;

        Console.WriteLine("=== JUEGO DEL AHORCADO ===");
        Console.WriteLine("Adivina la palabra secreta. Tienes {0} intentos.", intentosRestantes);

        while (intentosRestantes > 0 && !palabraAdivinada)
        {
            MostrarAhorcado(intentosRestantes);
            MostrarProgreso(palabraSecreta, letrasAdivinadas);

            Console.Write("\nIngresa una letra: ");
            char letra = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (letrasAdivinadas.Contains(letra))
            {
                Console.WriteLine(".");
                continue;
            }

            letrasAdivinadas.Add(letra);

            if (palabraSecreta.Contains(letra))
            {
                Console.WriteLine("¡Bien! La letra está en la palabra.");
            }
            else
            {
                intentosRestantes--;
                Console.WriteLine("Incorrecto. Te quedan {0} intentos.", intentosRestantes);
            }

            palabraAdivinada = VerificarVictoria(palabraSecreta, letrasAdivinadas);
        }

        if (palabraAdivinada)
        {
            Console.WriteLine("\n¡Felicidades! Adivinaste la palabra: {0}", palabraSecreta);
        }
        else
        {
            MostrarAhorcado(0);
            Console.WriteLine("\nPerdiste. La palabra era: {0}", palabraSecreta);
        }
    }

    static void MostrarProgreso(string palabra, HashSet<char> letrasAdivinadas)
    {
        foreach (char c in palabra)
        {
            if (letrasAdivinadas.Contains(c))
                Console.Write(c + " ");
            else
                Console.Write("_ ");
        }
        Console.WriteLine();
    }

    static bool VerificarVictoria(string palabra, HashSet<char> letrasAdivinadas)
    {
        foreach (char c in palabra)
        {
            if (!letrasAdivinadas.Contains(c))
                return false;
        }
        return true;
    }

    static void MostrarAhorcado(int intentos)
    {
        string[] estados = {
            @"
   +---+
   |   |
   O   |
  /|\  |
  / \  |
       |
=========",
            @"
   +---+
   |   |
   O   |
  /|\  |
  /    |
       |
=========",
            @"
   +---+
   |   |
   O   |
  /|\  |
       |
       |
=========",
            @"
   +---+
   |   |
   O   |
  /|   |
       |
       |
=========",
            @"
   +---+
   |   |
   O   |
   |   |
       |
       |
=========",
            @"
   +---+
   |   |
   O   |
       |
       |
       |
=========",
            @"
   +---+
   |   |
       |
       |
       |
       |
========="
        };

        Console.WriteLine(estados[6 - intentos]);
    }
}