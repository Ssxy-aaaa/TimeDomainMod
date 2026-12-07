using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Localization;
using Terraria.ModLoader;
using TimeDomain.Content.Items.Consumables;
using TimeDomain.Content.NPCs.Bosses.PrimordialSlime;

namespace TimeDomain.Common.Systems
{
    public class ModCollaborativeContentSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            BossChecklist_Check();
        }
        public LocalizedText GetNPCSpawnInfo(string entryName) => Mod.GetLocalization($"NPCs.{entryName}.spawnInfo");
        public void BossChecklist_Check()
        {
            Mod bossChecklist;
            ModLoader.TryGetMod("BossChecklist", out bossChecklist);
            if (bossChecklist == null)
                return;

            AddTimeDomainBossChecklist(Mod, bossChecklist);
        }
        public void AddTimeDomainBossChecklist(Mod timeDomain, Mod bossChecklist)
        {
            AddBoss<PrimordialSlime>("PrimordialSlime", DownedBossSystem.downedPrimordialSlime, ModContent.ItemType<CursedGel>());

            void AddBoss<T>(string BossName, bool NPCflag,int SpawnItem,int BossBag=-1) where T : ModNPC
            {
                string entryName = BossName;
                ModCollaborativeContent.BossChecklist.BossChecklistProgression.TryGetValue(entryName, out float ProgressionValue);
                Func<bool> NPCFlag = () => NPCflag;//DownedBossSystem.downedEXABoss;
                int NPCType = ModContent.NPCType<T>();

                LocalizedText spawnInfo = GetNPCSpawnInfo(entryName) ?? LocalizedText.Empty;
                int spawnItems = SpawnItem;//ModContent.GetInstance<EXABoss>().SpawnItem;
                                           //ModContent.ItemType<EXABossBossBag>()
                List<int> collectibles = BossBag == -1 ? new List<int>() : new List<int>() { BossBag };
                AddNPC(bossChecklist, timeDomain, entryName, ProgressionValue, NPCFlag, NPCType, new Dictionary<string, object>
                {
                    ["displayName"] = timeDomain.GetLocalization($"NPCs.{entryName}.DisplayName"),
                    ["spawnInfo"] = () => spawnInfo,
                    ["spawnItems"] = spawnItems,
                    ["collectibles"] = collectibles,
                    //["customPortrait"] = customPortrait
                });
            }
        }
        public void OldC()
        {
            //LocalizedText spawnInfo = LocalizedText.Empty;
            //spawnInfo = Mod.GetLocalization("NPCs.PrimordialSlime.spawnInfo") ?? LocalizedText.Empty;

            //Dictionary<string, object> PrimordialSlimeNPCInfo = new Dictionary<string, object>()
            //{
            //    ["displayName"] = Mod.GetLocalization("NPCs.PrimordialSlime.DisplayName"),
            //    ["spawnInfo"] = (Func<LocalizedText>)(() => spawnInfo),
            //    ["spawnItems"] = ModContent.GetInstance<PrimordialSlime>().SpawnItem,
            //    ["collectibles"] = new List<int> { ModContent.ItemType<BrokenPocketWatch>() },
            //    //["customPortrait"] = customPortrait

            //};


            //bossChecklist.Call(
            //    "LogBoss",
            //    Mod,
            //    "PrimordialSlime",
            //    0.9f,
            //    (Func<bool>)(() => DownedBossSystem.downedPrimordialSlime),
            //    ModContent.NPCType<PrimordialSlime>(),
            //    PrimordialSlimeNPCInfo);

            //bossChecklist.Call("AddBossWithInfo", "PrimordialSlime", 0.9f, (Func<bool>)(() => DownedBossSystem.downedPrimordialSlime), "Use a [i:" + ModContent.ItemType<BrokenPocketWatch>() + "]");
        }
        public static void AddNPC(Mod bossChecklist, Mod mod, string NPCName, float value, Func<bool> NPCFlag, int NPCType, Dictionary<string, object> Info)
            => bossChecklist.Call("LogBoss", mod, NPCName, value, NPCFlag, NPCType, Info);
        public static class ModCollaborativeContent
        {
            public static class BossChecklist
            {
                public static Dictionary<string, float> BossChecklistProgression = new Dictionary<string, float>()
                {
                    { "BladderofCthulhu",1.5f},
                    { "IronEye",2.3f},
                    { "HerringBodiesofCthulhu", 2.4f },
                    { "PituitaryGlandofCthulhu",2.6f},
                    { "BronzeEye",3.5f},
                    { "TheRecoveryBringerVaccine",4.5f},
                    { "RabidMotherNest",4.6f},
                    { "SilverEye",5.4f},
                    { "LargeBowelofCthulhu",5.6f},

                    //SlimeKing = 1f;
                    //EyeOfCthulhu = 2f;
                    //EaterOfWorlds = 3f;
                    //QueenBee = 4f;
                    //Skeletron = 5f;
                    //WallOfFlesh = 6f;
                    //TheTwins = 7f;
                    //TheDestroyer = 8f;
                    //SkeletronPrime = 9f;
                    //Plantera = 10f;
                    //Golem = 11f;
                    //DukeFishron = 12f;
                    //LunaticCultist = 13f;
                    //Moonlord = 14f;
                };
            }
        }
    }
}
