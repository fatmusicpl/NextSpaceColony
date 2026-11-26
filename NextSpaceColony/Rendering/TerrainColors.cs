
using Microsoft.Xna.Framework;

namespace NextSpaceColony.Rendering
{
    public static class TerrainColors
    {
        // Water
        public static readonly Color Ocean =
            new Color(0x12, 0x3B, 0x66);

        public static readonly Color FreshWater =
            new Color(0x58, 0xB6, 0xD0);

        // Ground
        public static readonly Color Sand =
            new Color(0xDC, 0xC1, 0x8B);

        public static readonly Color Desert =
            new Color(0xC6, 0x5A, 0x3A);

        public static readonly Color RockyGround =
            new Color(0xA6, 0xA1, 0x8F);

        // Relief
        public static readonly Color Hills =
            new Color(0x85, 0x83, 0x6F);

        public static readonly Color Mountains =
            new Color(0x66, 0x6B, 0x70);

        // Cold regions
        public static readonly Color Snow =
            new Color(0xF4, 0xF5, 0xF2);

        public static readonly Color Ice =
            new Color(0xB8, 0xDF, 0xEB);
    }
}
