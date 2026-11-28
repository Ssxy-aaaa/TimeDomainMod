using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using TimeDomain.Content.Buffs;
using TimeDomain.Content.GlobalNPCs;

namespace TimeDomain.Content.Projectiles.Melee
{
    public class PlatinumThrowingKnifeProj : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.ShadowFlameKnife);
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = 28;
            Projectile.height = 28;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 origin = texture.Size() / 2f;

            for (int i = 1; i < Projectile.oldPos.Length; i++)
            {
                if (Projectile.oldPos[i] == Vector2.Zero)
                {
                    continue;
                }

                float progress = 1f - (float)i / Projectile.oldPos.Length;
                Color color = lightColor * progress * 0.4f;

                Vector2 drawPos = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;

                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.oldRot[i], origin, Projectile.scale, SpriteEffects.None, 0);

            }
            return true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<CrackedArmorDebuff>(), 240);

            CrackedArmorGlobalNPC book = target.GetGlobalNPC<CrackedArmorGlobalNPC>();
            book.crackStacks = System.Math.Min(book.crackStacks + 1, 3);

            if(book.crackStacks == 3)
            {
                target.immune[Projectile.owner] = 0;
                target.SimpleStrikeNPC(10, 0);
                book.crackStacks = 0;
                SoundEngine.PlaySound(SoundID.NPCHit4, target.Center);
            }
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }
    }
}