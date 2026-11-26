
using System;
using System.Linq;

namespace NextSpaceColony.Core
{
    public class MapSettings
    {
        // =====================================
        // ROZMIAR MAPY
        // =====================================
        public int MapWidth { get; set; } = 1600;
        public int MapHeight { get; set; } = 800;

        // =====================================
        // SEED
        // =====================================

        // Dokładnie 32 znaki alfanumeryczne
        public string Seed { get; set; } =
            "NextSpaceColony00000000000000001";

        // =====================================
        // OCEANY
        // Procent całej powierzchni planety
        // Zakres: 30-70%
        // =====================================

        private float _oceanPercent = 50f;

        public float OceanPercent
        {
            get => _oceanPercent;
            set => _oceanPercent = SetRange(
                value, 30f, 70f, nameof(OceanPercent));
        }

        // =====================================
        // RODZAJE POWIERZCHNI
        // Procenty liczone względem lądu
        // =====================================

        private float _sandPercent = 25f;

        public float SandPercent
        {
            get => _sandPercent;
            set => _sandPercent = SetRange(
                value, 10f, 40f, nameof(SandPercent));
        }

        private float _desertPercent = 25f;

        public float DesertPercent
        {
            get => _desertPercent;
            set => _desertPercent = SetRange(
                value, 10f, 40f, nameof(DesertPercent));
        }

        private float _rockyGroundPercent = 25f;

        public float RockyGroundPercent
        {
            get => _rockyGroundPercent;
            set => _rockyGroundPercent = SetRange(
                value, 10f, 40f, nameof(RockyGroundPercent));
        }

        private float _snowAndIcePercent = 3f;

        public float SnowAndIcePercent
        {
            get => _snowAndIcePercent;
            set => _snowAndIcePercent = SetRange(
                value, 1f, 5f, nameof(SnowAndIcePercent));
        }

        // =====================================
        // INTENSYWNOŚĆ FORMACJI TERENOWYCH
        // =====================================

        public TerrainAmount Mountains { get; set; } =
            TerrainAmount.Medium;

        public TerrainAmount Hills { get; set; } =
            TerrainAmount.Medium;

        public TerrainAmount Rivers { get; set; } =
            TerrainAmount.Medium;

        // =====================================
        // WALIDACJA USTAWIEŃ
        // =====================================

        public void Validate()
        {
            if (MapWidth <= 0 || MapHeight <= 0)
                throw new ArgumentException(
                    "Wymiary mapy muszą być większe od zera.");

            if (string.IsNullOrEmpty(Seed) ||
                Seed.Length != 32 ||
                !Seed.All(char.IsLetterOrDigit))
            {
                throw new ArgumentException(
                    "Seed musi zawierać dokładnie 32 znaki alfanumeryczne.");
            }

            float total =
                SandPercent +
                DesertPercent +
                RockyGroundPercent +
                SnowAndIcePercent;

            if (total > 100f)
            {
                throw new ArgumentException(
                    "Suma udziałów powierzchni lądowej nie może przekraczać 100%.");
            }
        }

        // =====================================
        // POMOCNICZA WALIDACJA ZAKRESÓW
        // =====================================

        private static float SetRange(
            float value,
            float min,
            float max,
            string propertyName)
        {
            if (!float.IsFinite(value) ||
                value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(
                    propertyName,
                    $"Wartość musi mieścić się w zakresie {min}-{max}%.");
            }

            return value;
        }
    }

    // =====================================
    // INTENSYWNOŚĆ TERENU
    // =====================================

    public enum TerrainAmount
    {
        Low,
        Medium,
        High
    }
}
