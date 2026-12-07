using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TimeDomain.Common.ModSceneEffects
{
    public class HallowBossMusicChange : ModSceneEffect
    {
        Player player = Main.player[Main.myPlayer];
        public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/Surrender");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossLow;
        public override bool IsSceneEffectActive(Player player)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
                if (Main.npc[i].type == NPCID.HallowBoss && Main.npc[i].active)
                    return true;
            return false;
        }
    }
}
