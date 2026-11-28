using Terraria;
using Terraria.ModLoader;
using TimeDomain.Content.Buffs;

namespace TimeDomain.Content.GlobalNPCs
{
    public class CrackedArmorGlobalNPC : GlobalNPC
    {
        public int crackStacks;
        public override bool InstancePerEntity => true;

        public override void PostAI(NPC npc)
        {
            if (crackStacks > 0 && !npc.HasBuff(ModContent.BuffType<CrackedArmorDebuff>()))
            {
                crackStacks = 0;
            }

            npc.defense = npc.defDefense - crackStacks;
        }

        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (crackStacks > 0 && projectile.DamageType == DamageClass.Ranged)
            {
                modifiers.FinalDamage *= 1f + 0.02f * crackStacks;
            }
        }
    }
}