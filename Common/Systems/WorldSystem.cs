using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace TimeDomain.Common.Systems
{
    public class WorldSystem : ModSystem
    {
        public override void SaveWorldData(TagCompound tag)
        {
            tag["CurModeName"] = TimeDomain.CurModeName;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            TimeDomain.CurModeName = tag.GetString("CurModeName");
        }
    }
}
