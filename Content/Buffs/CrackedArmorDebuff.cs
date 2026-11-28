using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TimeDomain.Content.Buffs
{
    public class CrackedArmorDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }
}