using System;

namespace NombrePremierApp
{
  class Program
  {
    static void Main()
    {
      Console.WriteLine("Application de vérification de nombre premier");
      Console.WriteLine("--------------------------------------------");

      while (true)
      {
        Console.Write("\nEntrez un nombre entier positif (ou 0 pour quitter) : ");
        string input = Console.ReadLine();

        // Vérification de la saisie
        if (!int.TryParse(input, out int nombre))
        {
          Console.WriteLine("Entrée invalide. Veuillez entrer un nombre entier positif.");
          continue;
        }

        // Condition de sortie
        if (nombre == 0)
        {
          break;
        }

        // Vérification si le nombre est premier
        if (EstPremier(nombre))
        {
          Console.WriteLine($"{nombre} est un nombre premier.");
        }
        else
        {
          Console.WriteLine($"{nombre} n'est pas un nombre premier.");
        }
      }

      Console.WriteLine("Merci d'avoir utilisé l'application. Au revoir !");
    }

    static bool EstPremier(int nombre)
    {
      // Les nombres inférieurs ou égaux à 1 ne sont pas premiers
      if (nombre <= 1)
      {
        return false;
      }

      // Vérification de la divisibilité jusqu'à la racine carrée du nombre
      for (int i = 2; i <= Math.Sqrt(nombre); i++)
      {
        if (nombre % i == 0)
        {
          return false;
        }
      }

      return true;
    }
  }
}