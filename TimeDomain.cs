using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using TimeDomain.Common.Globals.VanillaNPCAIOverrides;
using TimeDomain.Common.Systems;
using TimeDomain.Content.Items.Arrows;
using TimeDomain.Content.Items.Consumables;
using TimeDomain.Content.NPCs.Bosses.PrimordialSlime;

namespace TimeDomain
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class TimeDomain : Mod
    {
        public static TimeDomain Instance = ModContent.GetInstance<TimeDomain>();
        public static string CurModeName = "";
        public static bool AncientMode
        {
            get => CurModeName == "AncientMode";
            set
            {
                if (value)
                    CurModeName = "AncientMode";
                else
                    CurModeName = "";
            }
        }
        public List<ChatMessageContainer> ChatMessages = new List<ChatMessageContainer>();
        public object CM = new object();
        public override void PostSetupContent()
        {
            //Mod templateMod2 = ModLoader.GetMod("Terraria");

            //if (templateMod2 != null)
            //{
            //    // 获取TemplateMod2._text这个私有成员字段的句柄
            //    // 后面的两个过滤器一定要打对，才能准确索引到这个字段
            //    var targetText = templateMod2.GetType().GetField("_messages", BindingFlags.Instance | BindingFlags.NonPublic);
            //    // 接下来我们对TemplateMod2的实例进行修改
            //    //targetText.SetValue(templateMod2, “你才不是模板Mod”);
            //    CM = targetText;
            //}
            OverrideVa();
        }
        public static void OverrideVa()
        {

            TextureAssets.Item[4924] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Item_4924");
            TextureAssets.Item[1360] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Item_1360");
            TextureAssets.Item[2112] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Item_2112");
            TextureAssets.Item[3097] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Item_3097");
            TextureAssets.Item[3319] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Item_3319");

            TextureAssets.ArmorHead[154] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Armor_Head_154");


            TextureAssets.Extra[ExtrasID.MasterTrophyHeads] = ModContent.Request<Texture2D>("TimeDomain/Common/Textures/Item/Vanilla/Extra_198");

            ItemID.Sets.ShimmerTransformToItem[ItemID.MusketBall] = ModContent.ItemType<ShimmerBullet>();
        }
    }
}
