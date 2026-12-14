using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakWall.Source.Managers
{
    public enum BuildMode { None, Wall, Archer, Tower, Catapult, Barracks, Arsenal, Engineering, Demolish, Repair }

    public class BuildManager
    {
        public BuildMode CurrentMode = BuildMode.Wall;

        public void SelectMode(BuildMode mode, WaveManager waves)
        {
            bool unlocked = mode switch
            {
                BuildMode.Wall => waves.CanBuildWall,
                BuildMode.Archer => waves.CanPlaceArcher,
                BuildMode.Tower => waves.CanBuildTower,
                BuildMode.Catapult => waves.CanPlaceCatapult,
                BuildMode.Demolish => true, // всегда доступно
                BuildMode.Repair => true,   // всегда доступно
                _ => false
            };
            if (unlocked) CurrentMode = mode;
        }
    }
}
