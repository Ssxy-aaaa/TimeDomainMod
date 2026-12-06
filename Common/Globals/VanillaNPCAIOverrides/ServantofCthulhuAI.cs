using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TimeDomain.Common.Globals.VanillaNPCAIOverrides
{
    public static class ServantofCthulhuAI
    {
        public static NPC thisNPC = null;
        public static int DushNPCNum = 0;
        public static float speed = 0.05f;
        public static Player player => Main.player[thisNPC.target];
        public static void ChangeVanillaAI(NPC npc)
        {
            //Main.NewText(npc.ai[2]);
            thisNPC = npc;
            npc.TargetClosest(true);
            npc.ai[1]++;
            if (npc.ai[2] > 0)
            {
                npc.defense = 0;
                npc.knockBackResist = 0;
            }
            else
            { 
                npc.defense = 5;
                npc.knockBackResist = 0.1f;
            }
            if (npc.ai[2] == 0)
            {
                if (DushNPCNum < 3)
                {
                    npc.ai[2] = 450;
                    DushNPCNum++;
                }
                Vector2 toP = player.Center - npc.Center;
                npc.velocity += (toP / toP.Length()) * speed;
                npc.rotation = toP.ToRotation() - MathHelper.PiOver2;
            }
            if (npc.ai[2] == 450)
            {
                Vector2 toP = player.Center - npc.Center;
                npc.velocity = (toP / toP.Length()) * 8;
                npc.rotation = toP.ToRotation() - MathHelper.PiOver2;
            }
            if (npc.ai[2] == 1) DushNPCNum--;
            if (npc.ai[2] > 0)
            {
                if (npc.ai[2] == 360)
                {
                    npc.velocity *= 0.5f;
                }
                if (npc.ai[2] < 360)
                {
                    Vector2 toP = player.Center - npc.Center;
                    npc.velocity += (toP / toP.Length()) * speed;
                    npc.rotation = toP.ToRotation() - MathHelper.PiOver2;
                }
                npc.ai[2]--;
            }
        }
    }
}
