using System;
using System.Numerics;
using System.Security.Cryptography;
using System.Collections.Generic;

namespace GrandNombrePremierApp
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Application de vérification de grands nombres premiers");
      Console.WriteLine("----------------------------------------------------");

      while (true)
      {
        Console.Write("\nEntrez un grand nombre à vérifier (ou 'q' pour quitter) : ");
        string input = Console.ReadLine();

        if (input.ToLower() == "q")
        {
          break;
        }

        if (!BigInteger.TryParse(input, out BigInteger nombre))
        {
          Console.WriteLine("Entrée invalide. Veuillez entrer un nombre entier valide.");
          continue;
        }

        bool estProbablementPremier = EstProbablementPremier(nombre, 10);

        if (estProbablementPremier)
        {
          Console.WriteLine($"{nombre} est probablement premier.");
        }
        else
        {
          Console.WriteLine($"{nombre} n'est pas premier.");
          List<BigInteger> diviseurs = TrouveDiviseurs(nombre);
          Console.WriteLine($"Diviseurs trouvés : {string.Join(", ", diviseurs)}");
        }
      }

      Console.WriteLine("Merci d'avoir utilisé l'application. Au revoir !");
    }

    static bool EstProbablementPremier(BigInteger n, int k)
    {
      if (n <= 1 || n == 4)
        return false;
      if (n <= 3)
        return true;

      // Trouver d et s
      BigInteger d = n - 1;
      int s = 0;
      while (d % 2 == 0)
      {
        d /= 2;
        s++;
      }

      // Utiliser un générateur de nombres aléatoires cryptographiquement sûr
      using (var rng = new RNGCryptoServiceProvider())
      {
        byte[] bytes = new byte[n.ToByteArray().Length];

        for (int i = 0; i < k; i++)
        {
          BigInteger a;
          do
          {
            rng.GetBytes(bytes);
            a = new BigInteger(bytes);
          } while (a < 2 || a >= n - 2);

          BigInteger x = BigInteger.ModPow(a, d, n);
          if (x == 1 || x == n - 1)
            continue;

          bool continuer = false;
          for (int r = 1; r < s; r++)
          {
            x = BigInteger.ModPow(x, 2, n);
            if (x == n - 1)
            {
              continuer = true;
              break;
            }
          }

          if (continuer)
            continue;

          return false;
        }
      }

      return true;
    }

    static List<BigInteger> TrouveDiviseurs(BigInteger n)
    {
      var diviseurs = new List<BigInteger>();
      BigInteger racine = Racine(n);

      for (BigInteger i = 1; i <= racine; i++)
      {
        if (n % i == 0)
        {
          diviseurs.Add(i);
          if (i != n / i) // Évite les doublons pour les carrés parfaits
          {
            diviseurs.Add(n / i);
          }
        }
      }

      diviseurs.Sort();
      return diviseurs;
    }

    static BigInteger Racine(BigInteger n)
    {
      if (n == 0) return 0;
      if (n > 0)
      {
        int bitLength = Convert.ToInt32(Math.Ceiling(BigInteger.Log(n, 2)));
        BigInteger root = BigInteger.One << (bitLength / 2);

        while (!IsSqrt(n, root))
        {
          root += n / root;
          root /= 2;
        }

        return root;
      }

      throw new ArithmeticException("NaN");
    }

    static bool IsSqrt(BigInteger n, BigInteger root)
    {
      BigInteger lowerBound = root * root;
      BigInteger upperBound = (root + 1) * (root + 1);

      return (n >= lowerBound && n < upperBound);
    }
  }
}