using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using TimeDomain.Content.Buffs;
using TimeDomain.Content.Items.Weapons.Common;
using TimeDomain.Content.Items.Weapons.Summon.Whip;

namespace TimeDomain.Common.Globals
{
    public class VanillaProjectileChange : GlobalProjectile
    {
        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (!TimeDomain.AncientMode)
            {
                return base.PreDraw(projectile, ref lightColor);
            }
            if (NPC.crimsonBoss != -1)
            {
                if (Main.npc[NPC.crimsonBoss].ai[0] < 0)
                {
                    //for (int i = 0; i < Main.projectile.Length; i++)
                    //{
                    if (Main.getGoodWorld)
                    {
                        Player p = Main.player[Main.myPlayer];
                        Vector2 a = projectile.position - p.Center;
                        Vector2 v1 = p.Center - Main.screenPosition + new Vector2(-a.X, a.Y);
                        Vector2 v2 = p.Center - Main.screenPosition + new Vector2(a.X, -a.Y);
                        Vector2 v3 = p.Center - Main.screenPosition + new Vector2(-a.X, -a.Y);
                        //Texture2D projTex = TextureAssets.Projectile[Main.projectile[i].type].Value;
                        Texture2D projTex = TextureAssets.Projectile[projectile.type].Value;
                        float A = projectile.rotation;
                        float R1 = MathHelper.TwoPi - A;
                        float R2 = MathHelper.Pi + R1;
                        float R3 = MathHelper.Pi + A;
                        ///bool TeX = false;
                        //projectile.frameCounter
                        //Main.spriteBatch.Draw(projTex, projectile.Center, null/*new Rectangle?(projectile.frame)*/, lightColor, projectile.rotation - MathHelper.Pi / 2, new Vector2(projectile.width / 2, projectile.height / 2), projectile.scale, SpriteEffects.None, 0);
                        Vector2 DrawOrigin = new Vector2(projectile.width, projectile.height);
                        Main.spriteBatch.Draw(projTex, v1, new Rectangle?(new Rectangle(0, projectile.frameCounter * (projTex.Height / Main.projFrames[projectile.type]), projTex.Width, projTex.Height / Main.projFrames[projectile.type])), lightColor, R1/* + MathHelper.Pi / 2*/, DrawOrigin, projectile.scale, SpriteEffects.None, 0);
                        Main.spriteBatch.Draw(projTex, v2, new Rectangle?(new Rectangle(0, projectile.frameCounter * (projTex.Height / Main.projFrames[projectile.type]), projTex.Width, projTex.Height / Main.projFrames[projectile.type])), lightColor, R2/* + MathHelper.Pi / 2*/, DrawOrigin, projectile.scale, SpriteEffects.None, 0);
                        Main.spriteBatch.Draw(projTex, v3, new Rectangle?(new Rectangle(0, projectile.frameCounter * (projTex.Height / Main.projFrames[projectile.type]), projTex.Width, projTex.Height / Main.projFrames[projectile.type])), lightColor, R3/* + MathHelper.Pi / 2*/, DrawOrigin, projectile.scale, SpriteEffects.None, 0);


                        //for (int i = 0; i < Main.dust.Length; i++)
                        //{
                        //    int num2 = Main.dust[i].type / 100;
                        //    Dust dust2 = Main.dust[i];
                        //    dust2.frame.X = dust2.frame.X - 1000 * num2;
                        //    Dust dust3 = Main.dust[i];
                        //    dust3.frame.Y = dust3.frame.Y + 30 * num2;


                        //    Texture2D dustTex = TextureAssets.Dust.Value;
                        //    Vector2 Da = Main.dust[i].position - p.position;
                        //    Vector2 Dv1 = p.position - Main.screenPosition + new Vector2(-Da.X, Da.Y);
                        //    //int dust1 = Dust.NewDust(Dv1, projectile.width,projectile.height,,);
                        //    Main.spriteBatch.Draw(dustTex, Dv1, dust2.frame, lightColor, 0, new Vector2(projectile.width / 2, projectile.height / 2), projectile.scale, SpriteEffects.None, 0);
                        //    Vector2 Dv2 = p.position - Main.screenPosition + new Vector2(Da.X, -Da.Y);
                        //    Main.spriteBatch.Draw(dustTex, Dv2, dust2.frame, lightColor, 0, new Vector2(projectile.width / 2, projectile.height / 2), projectile.scale, SpriteEffects.None, 0);
                        //    Vector2 Dv3 = p.position - Main.screenPosition + new Vector2(-Da.X, -Da.Y);
                        //    Main.spriteBatch.Draw(dustTex, Dv3, dust2.frame, lightColor, 0, new Vector2(projectile.width / 2, projectile.height / 2), projectile.scale, SpriteEffects.None, 0);
                        //}
                    }
                    //}
                }
            }
            return base.PreDraw(projectile, ref lightColor);
        }
        public void InnerBOKProjDraw(Projectile npc, int type, SpriteBatch spriteBatch, Color color)
        {
            Vector2 halfSize;
            halfSize = new Vector2((TextureAssets.Projectile[type].Width() / 2), (TextureAssets.Projectile[type].Height() / Main.npcFrameCount[type] / 2));
            color = npc.GetAlpha(color);
            for (int i = 0; i < 4; i++)
            {
                Vector2 DrawPosition = npc.position;
                float AX = Math.Abs(npc.Center.X - Main.player[Main.myPlayer].Center.X);
                float AY = Math.Abs(npc.Center.Y - Main.player[Main.myPlayer].Center.Y);
                if (i == 0 || i == 2)
                {
                    DrawPosition.X = Main.player[Main.myPlayer].Center.X + AX;
                }
                else
                {
                    DrawPosition.X = Main.player[Main.myPlayer].Center.X - AX;
                }
                DrawPosition.X -= (float)(npc.width / 2);
                if (i == 0 || i == 1)
                {
                    DrawPosition.Y = Main.player[Main.myPlayer].Center.Y + AY;
                }
                else
                {
                    DrawPosition.Y = Main.player[Main.myPlayer].Center.Y - AY;
                }
                DrawPosition.Y -= (float)(npc.height / 2);
                Texture2D projTex = TextureAssets.Projectile[npc.type].Value;
                Rectangle frame = new Rectangle(0, npc.frameCounter * (projTex.Height / Main.projFrames[npc.type]), projTex.Width, projTex.Height / Main.projFrames[npc.type]);
                spriteBatch.Draw(TextureAssets.Projectile[type].Value, new Vector2(DrawPosition.X - Main.screenPosition.X + (float)(npc.width / 2) - (float)TextureAssets.Projectile[type].Width() * npc.scale / 2f + halfSize.X * npc.scale, DrawPosition.Y - Main.screenPosition.Y + (float)npc.height - (float)TextureAssets.Projectile[type].Height() * npc.scale / (float)Main.npcFrameCount[type] + 4f + halfSize.Y * npc.scale + 50f * npc.scale + 0 + npc.gfxOffY), new Rectangle?(), color, npc.rotation, halfSize, npc.scale, SpriteEffects.None, 0f);
            }
        }
        public void InnerBOKDraw(NPC npc, int type, SpriteBatch spriteBatch, Color color)
        {
            Vector2 halfSize;
            halfSize = new Vector2((TextureAssets.Npc[type].Width() / 2), (TextureAssets.Npc[type].Height() / Main.npcFrameCount[type] / 2));
            color = npc.GetAlpha(color);
            for (int i = 0; i < 4; i++)
            {
                Vector2 DrawPosition = npc.position;
                float AX = Math.Abs(npc.Center.X - Main.player[Main.myPlayer].Center.X);
                float AY = Math.Abs(npc.Center.Y - Main.player[Main.myPlayer].Center.Y);
                if (i == 0 || i == 2)
                {
                    DrawPosition.X = Main.player[Main.myPlayer].Center.X + AX;
                }
                else
                {
                    DrawPosition.X = Main.player[Main.myPlayer].Center.X - AX;
                }
                DrawPosition.X -= (float)(npc.width / 2);
                if (i == 0 || i == 1)
                {
                    DrawPosition.Y = Main.player[Main.myPlayer].Center.Y + AY;
                }
                else
                {
                    DrawPosition.Y = Main.player[Main.myPlayer].Center.Y - AY;
                }
                DrawPosition.Y -= (float)(npc.height / 2);
                spriteBatch.Draw(TextureAssets.Npc[type].Value, new Vector2(DrawPosition.X - Main.screenPosition.X + (float)(npc.width / 2) - (float)TextureAssets.Npc[type].Width() * npc.scale / 2f + halfSize.X * npc.scale, DrawPosition.Y - Main.screenPosition.Y + (float)npc.height - (float)TextureAssets.Npc[type].Height() * npc.scale / (float)Main.npcFrameCount[type] + 4f + halfSize.Y * npc.scale + 50f * npc.scale + 0 + npc.gfxOffY), new Rectangle?(npc.frame), color, npc.rotation, halfSize, npc.scale, SpriteEffects.None, 0f);
            }
        }
        public override bool PreAI(Projectile projectile)
        {
            //if (projectile.type == ProjectileID.BloodNautilusShot)
            //{
            //    //projectile.rotation = projectile.velocity.ToRotation() - MathHelper.Pi / 2;
            //    return false;
            //}
            if (projectile.type == ProjectileID.GoldenShowerHostile)
            {
                for (int i = 0; i < 3; i++)
                {
                    float num121 = projectile.velocity.X / 3f * (float)i;
                    float num122 = projectile.velocity.Y / 3f * (float)i;
                    int num123 = 14;
                    int num124 = Dust.NewDust(new Vector2(projectile.position.X + (float)num123, projectile.position.Y + (float)num123), projectile.width - num123 * 2, projectile.height - num123 * 2, DustID.Ichor, 0f, 0f, 100, default(Color), 1f);
                    Main.dust[num124].noGravity = true;
                    Dust dust35 = Main.dust[num124];
                    Dust dust212 = dust35;
                    dust212.velocity *= 0.1f;
                    dust35 = Main.dust[num124];
                    dust212 = dust35;
                    dust212.velocity += projectile.velocity * 0.5f;
                    Main.dust[num124].position.X -= num121;
                    Main.dust[num124].position.Y -= num122;
                }
                if (Main.rand.Next(8) == 0)
                {
                    int num125 = 16;
                    int num126 = Dust.NewDust(new Vector2(projectile.position.X + (float)num125, projectile.position.Y + (float)num125), projectile.width - num125 * 2, projectile.height - num125 * 2, DustID.Ichor, 0f, 0f, 100, default(Color), 0.5f);
                    Dust dust36 = Main.dust[num126];
                    Dust dust212 = dust36;
                    dust212.velocity *= 0.25f;
                    dust36 = Main.dust[num126];
                    dust212 = dust36;
                    dust212.velocity += projectile.velocity * 0.5f;
                }
                return false;
            }
            if (projectile.type == ProjectileID.BloodNautilusShot)
            {
                if (projectile.localAI[0] == 0f)
                {
                    SoundEngine.PlaySound(SoundID.Item171, new Vector2?(projectile.Center), null);
                    projectile.localAI[0] = 1f;
                    for (int num162 = 0; num162 < 8; num162++)
                    {
                        Dust dust40 = Main.dust[Dust.NewDust(projectile.position, projectile.width, projectile.height, DustID.Blood, projectile.velocity.X, projectile.velocity.Y, 100, default(Color), 1f)];
                        dust40.velocity = (Main.rand.NextFloatDirection() * 3.1415927f).ToRotationVector2() * 2f + projectile.velocity.SafeNormalize(Vector2.Zero) * 2f;
                        dust40.scale = 0.9f;
                        dust40.fadeIn = 1.1f;
                        dust40.position = projectile.Center;
                    }
                }
                projectile.alpha -= 20;
                if (projectile.alpha < 0)
                {
                    projectile.alpha = 0;
                }
                for (int num163 = 0; num163 < 2; num163++)
                {
                    Dust dust41 = Main.dust[Dust.NewDust(projectile.position, projectile.width, projectile.height, DustID.Blood, projectile.velocity.X, projectile.velocity.Y, 100, default(Color), 1f)];
                    dust41.velocity = dust41.velocity / 4f + projectile.velocity / 2f;
                    dust41.scale = 1.2f;
                    dust41.position = projectile.Center + Main.rand.NextFloat() * projectile.velocity * 2f;
                }
                for (int num164 = 1; num164 < projectile.oldPos.Length; num164++)
                {
                    if (projectile.oldPos[num164] == Vector2.Zero)
                    {
                        break;
                    }
                    if (Main.rand.Next(3) == 0)
                    {
                        Dust dust42 = Main.dust[Dust.NewDust(projectile.oldPos[num164], projectile.width, projectile.height, DustID.Blood, projectile.velocity.X, projectile.velocity.Y, 100, default(Color), 1f)];
                        dust42.velocity = dust42.velocity / 4f + projectile.velocity / 2f;
                        dust42.scale = 1.2f;
                        dust42.position = projectile.oldPos[num164] + projectile.Size / 2f + Main.rand.NextFloat() * projectile.velocity * 2f;
                    }
                }
                projectile.rotation = projectile.velocity.ToRotation() + MathHelper.PiOver2;
                return false;
            }
            return base.PreAI(projectile);
        }
        public override void OnHitPlayer(Projectile projectile, Player target, Player.HurtInfo info)
        {
            if (projectile.type == ProjectileID.DeathLaser)
            {
                if (ChangeAI == 1)
                {
                    target.AddBuff(BuffID.Darkness, 180);
                }
            }
        }
        public override bool InstancePerEntity => true;
        int ChangeAI = 0;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            ChangeAI = 0;
            if (projectile.type == ProjectileID.DeathLaser)
            {
                if (projectile.ai[0] == NPCID.EyeofCthulhu)
                {
                    ChangeAI = 1;
                }
            }
        }
        public override void SetDefaults(Projectile projectile)
        {
            if (projectile.type == ProjectileID.PulseBolt)
            {
                projectile.penetrate = -1;
            }
        }
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.type == ProjectileID.PulseBolt)
            {
                target.AddBuff(BuffID.Electrified, 60 * 2);
            }


            if (projectile.type == ModContent.ProjectileType<OpticNeuronProj>())
            {
                if (projectile.owner == Main.myPlayer)
                {
                    if (projectile.damage > 0)
                    {
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            if (Main.projectile[i].type == ModContent.ProjectileType<OpticNeuronProj>())
                            {
                                projectile.damage = (int)((double)projectile.damage * 0.9);
                            }
                        }
                    }
                }
            }

            if (projectile.type == ModContent.ProjectileType<OpticNeuronProj>())
            {
                if (projectile.owner == Main.myPlayer)
                {
                    if (projectile.damage > 0)
                    {
                        target.AddBuff(ModContent.BuffType<OpticNeuronBuff>(), 240);
                    }
                }
            }

            if (!projectile.npcProj && !projectile.trap && (projectile.minion || ProjectileID.Sets.MinionShot[projectile.type] || projectile.sentry || ProjectileID.Sets.SentryShot[projectile.type]))
            {
                if (projectile.damage > 0)
                {
                    if (target.HasBuff(ModContent.BuffType<OpticNeuronBuff>()))
                    {
                        //target.RequestBuffRemoval(ModContent.BuffType<OpticNeuronBuff>());
                        //target.buffTime[ModContent.BuffType<OpticNeuronBuff>()] = 0;
                        //target.buffType[ModContent.BuffType<OpticNeuronBuff>()] = 0;
                        //target.DelBuff(ModContent.BuffType<OpticNeuronBuff>());
                        for (int i = 0; i < 20; i++)
                        {
                            if (target.buffType[i] == ModContent.BuffType<OpticNeuronBuff>())
                            {
                                target.buffTime[i] = 0;
                            }
                        }
                        int proj = Projectile.NewProjectile(projectile.GetSource_FromThis(), target.Center + new Vector2(Main.rand.Next(-40, 40), Main.rand.Next(-40, 40)), Vector2.Normalize(target.Center - projectile.Center) * -5f, ModContent.ProjectileType<OpticNeuronProj2>(), damageDone, 5);
                        for (int i = 0; i < 7; i++)
                        {
                            int L = Main.rand.Next(9, 15);
                            int dust = Dust.NewDust(projectile.Center, L, L, DustID.Blood, Main.rand.Next(-4, 4), Main.rand.Next(-4, 4));
                            Main.dust[dust].noGravity = true;
                            Main.dust[dust].velocity *= 9 / L;
                            Main.dust[dust].scale = L / 6;
                            //Main.dust[dust].alpha = 255;
                        }
                    }
                }
            }
                        int num = 1100;
            for (int i = 0; i < 255; i++)
            {
                if (Main.player[i].active && !Main.player[i].dead && (target.Center - Main.player[i].position).Length() < (float)num && Main.player[i].inventory[Main.player[i].selectedItem].type == ModContent.ItemType<VampireStaff>() && Main.player[i].itemAnimation > 0)
                {
                    if (i == Main.myPlayer)
                    {
                        Main.player[i].soulDrain += 10;
                    }
                    if (Main.rand.Next(3) != 0)
                    {
                        Vector2 center = target.Center;
                        center.X += (float)Main.rand.Next(-100, 100) * 0.05f;
                        center.Y += (float)Main.rand.Next(-100, 100) * 0.05f;
                        center += target.velocity;
                        int num2 = Dust.NewDust(center, 1, 1, DustID.LifeDrain, 0f, 0f, 0, default(Color), 1f);
                        Main.dust[num2].velocity *= 0f;
                        Main.dust[num2].scale = (float)Main.rand.Next(70, 85) * 0.01f;
                        Main.dust[num2].fadeIn = (float)(i + 1);
                    }
                }
            }
        }
        //public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        //{
        //    if (Main.player[Main.myPlayer].HeldItem.type == ModContent.ItemType<OpticNeuron>())
        //    {
        //        if (projectile.type != ModContent.ProjectileType<OpticNeuronProj2>() && projectile.type != ModContent.ProjectileType<OpticNeuronProj>())
        //        {
        //            if (projectile.DamageType == DamageClass.Summon || projectile.DamageType == DamageClass.SummonMeleeSpeed)
        //            {
        //                Player player = Main.player[Main.myPlayer];
        //                int damage;
        //                int DL = Main.player[Main.myPlayer].HeldItem.damage;/*(int)(player.statLifeMax2 * 0.2f);*/
        //                damage = DL;
        //                if (damage > projectile.damage)
        //                    damage = projectile.damage;
        //                int proj = Projectile.NewProjectile(projectile.GetSource_FromThis(), target.Center + new Vector2(Main.rand.Next(-40, 40), Main.rand.Next(-40, 40)), Vector2.Normalize(target.Center - projectile.Center) * -5f, ModContent.ProjectileType<OpticNeuronProj2>(), damage, 5);
        //            }
        //        }
        //    }
        //}
    }
}
