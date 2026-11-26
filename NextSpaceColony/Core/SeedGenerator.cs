
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NextSpaceColony.Core
{
    public static class SeedGenerator
    {
        private const string Characters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        // Generuje losowy seed o długości 32 znaków.
        public static string GenerateRandomSeed()
        {
            char[] seed = new char[32];

            for (int i = 0; i < seed.Length; i++)
            {
                seed[i] = Characters[
                    RandomNumberGenerator.GetInt32(Characters.Length)
                ];
            }

            return new string(seed);
        }

        // Sprawdza poprawność seeda.
        public static bool IsValidSeed(string seed)
        {
            return seed != null &&
                   seed.Length == 32 &&
                   seed.All(c => Characters.Contains(c));
        }

        // Zamienia seed na stabilną liczbę całkowitą.
        public static int GetSeedValue(string seed)
        {
            if (!IsValidSeed(seed))
                throw new ArgumentException("Invalid seed.", nameof(seed));

            byte[] bytes = Encoding.UTF8.GetBytes(seed);
            byte[] hash = SHA256.HashData(bytes);

            return BitConverter.ToInt32(hash, 0);
        }

        // Tworzy generator liczb pseudolosowych dla danego seeda.
        public static Random CreateRandom(string seed)
        {
            return new Random(GetSeedValue(seed));
        }
    }
}
