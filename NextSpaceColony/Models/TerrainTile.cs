
namespace NextSpaceColony.Models
{
    public class TerrainTile
    {
        // Wysokość terenu
        public float Elevation { get; set; }

        // Rodzaj powierzchni
        public SurfaceType Surface { get; set; }

        // Ukształtowanie terenu
        public ReliefType Relief { get; set; }
    }
}
