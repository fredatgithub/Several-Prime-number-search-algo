using System;
using System.Collections.Generic;
using System.Linq;

namespace CribleEratostheneApp
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Application du Crible d'Ératosthène");
      Console.WriteLine("-----------------------------------");

      while (true)
      {
        Console.Write("\nEntrez la limite supérieure pour trouver les nombres premiers (ou 0 pour quitter) : ");
        string input = Console.ReadLine();

        // Vérification de la saisie
        if (!int.TryParse(input, out int limite) || limite < 0)
        {
          Console.WriteLine("Entrée invalide. Veuillez entrer un nombre entier positif.");
          continue;
        }

        // Condition de sortie
        if (limite == 0)
        {
          break;
        }

        // Application du crible d'Ératosthène
        List<int> nombresPremiers = CribleEratosthene(limite);

        // Affichage des résultats
        Console.WriteLine($"Nombres premiers jusqu'à {limite} :");
        Console.WriteLine(string.Join(", ", nombresPremiers));
        Console.WriteLine($"Total de nombres premiers trouvés : {nombresPremiers.Count}");
      }

      Console.WriteLine("Merci d'avoir utilisé l'application. Au revoir !");
    }

    static List<int> CribleEratosthene(int limite)
    {
      // Initialisation du tableau de booléens
      bool[] estPremier = Enumerable.Repeat(true, limite + 1).ToArray();
      estPremier[0] = estPremier[1] = false;

      // Application du crible
      for (int i = 2; i * i <= limite; i++)
      {
        if (estPremier[i])
        {
          for (int j = i * i; j <= limite; j += i)
          {
            estPremier[j] = false;
          }
        }
      }

      // Création de la liste des nombres premiers
      List<int> nombresPremiers = new List<int>();
      for (int i = 2; i <= limite; i++)
      {
        if (estPremier[i])
        {
          nombresPremiers.Add(i);
        }
      }

      return nombresPremiers;
    }
  }
}