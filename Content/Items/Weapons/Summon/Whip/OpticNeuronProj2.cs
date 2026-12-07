using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace TimeDomain.Content.Items.Weapons.Summon.Whip
{
    public class OpticNeuronProj2 : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Default;
            Projectile.timeLeft = 360;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
        }
        public void UpdateFrame()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 6)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }
            if (Projectile.frame > 2)
            {
                Projectile.frame = 0;
            }
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }
        public int Timer = 0;

        public NPC npc => Main.npc[TargetWhoAmI];
        public int TargetWhoAmI = -1;
        public override bool? CanHitNPC(NPC target)
        {
            if (Timer <= 40)
            {
                return false;
            }
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 7; i++)
            {
                int L = Main.rand.Next(6, 12);
                int dust = Dust.NewDust(Projectile.Center, L, L, DustID.Blood, Main.rand.Next(-4, 4), Main.rand.Next(-4, 4));
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 9 / L;
                Main.dust[dust].scale = L / 6;
            }
        }
        public override void AI()
        {
            bool NPCNULL = false;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.Pi / 2;
            Timer++;
            if (TargetWhoAmI == -1 || npc == null || !npc.active)
            {
                TargetWhoAmI = Projectile.FindTargetWithLineOfSight(1200);
                NPCNULL = TargetWhoAmI == -1 || npc == null || !npc.active;
            }
            if (Timer <= 40)
            {
                if (Timer == 20)
                {
                    Projectile.velocity += new Vector2(Main.rand.Next(-1, 1), Main.rand.Next(-1, 1));
                }
            }
            else
            {
                #region oldAIV
                //    float L = Projectile.velocity.Length();
                //    Vector2 ToTargetV = NPCNULL || npc.friendly ? Main.player[Projectile.owner].Center - Projectile.Center : npc.Center - Projectile.Center;
                //    float s = 0.01f + (float)Timer / 7500;
                //    Projectile.velocity = Vector2.Normalize(Projectile.velocity + (ToTargetV * s)) * L;
                #endregion
                Projectile.velocity = Vector2.SmoothStep(Projectile.velocity, (npc.Center-Projectile.Center).SafeNormalize(Vector2.Zero) * 7, 0.2f);
                if (Timer % 6 == 0)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        int dL = Main.rand.Next(6, 12);
                        int dust = Dust.NewDust(Projectile.Center, dL, dL, DustID.Blood, Main.rand.Next(-4, 4), Main.rand.Next(-4, 4));
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 9 / dL;
                        Main.dust[dust].scale = dL / 6;
                    }
                }
                if (Timer <= 180)
                    Projectile.velocity *= 1.01f;
                if(Timer > 300)
                    Projectile.Kill();
            }


            UpdateFrame();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Timer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Timer = reader.ReadInt32();
        }
    }
}
