using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TimeDomain.Content.Projectiles.Melee;

namespace TimeDomain.Content.Items.Weapons.Melee
{
    public class PlatinumThrowingKnife : ModItem
    {
        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.ShadowFlameKnife);
            Item.damage = 9;
            Item.shoot = ModContent.ProjectileType<GoldThrowingKnifeProj>();
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.PlatinumBar, 4);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}