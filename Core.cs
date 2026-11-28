using Alta;
using Alta.Caves;
using Alta.Inventory;
using Alta.Loot;
using MelonLoader;
using Mono.CSharp;
using System.Reflection;
using UnityEngine;

[assembly: MelonInfo(typeof(CustomDistributionAPI.Core), "CustomDistributionAPI", "1.0.0", "CGNik", null)]
[assembly: MelonGame("Alta", "A Township Tale")]

namespace CustomDistributionAPI
{
    public class Core : MelonMod
    {
        public static LootTable CreateEmptyLootTable(string name)
        {
            LootTable lootTable = ScriptableObject.CreateInstance<LootTable>();
            lootTable.name = name;
            return lootTable;
        }

        public static void AddEmptyRarityListToLootTable(LootTable lootTable, Rarity rarity)
        {
            LootTable.RarityList rarityList = new();
            typeof(LootTable.RarityList).GetField("topic", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(rarityList, rarity);
            typeof(LootTable.RarityList).GetField("entries", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(rarityList, new LootTable.Entry[0]);
            typeof(LootTable.RarityList).GetField("festivityEntries", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(rarityList, new LootTable.FestivityList[0]);
            ((List<LootTable.RarityList>)typeof(LootTable).GetField("entries", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(lootTable)).Add(rarityList);
        }

        public static void AddToRarityList(LootTable.RarityList rarityList, Item item, int minimum, int maximum)
        {
            LootTable.Entry entry = new();
            typeof(LootTable.Entry).GetField("item", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(entry, item);
            typeof(LootTable.Entry).GetField("minimum", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(entry, minimum);
            typeof(LootTable.Entry).GetField("maximum", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(entry, maximum);
            List<LootTable.Entry> entries = rarityList.Entries.ToList();
            entries.Add(entry);
            typeof(LootTable.RarityList).GetField("entries", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(rarityList, entries.ToArray());
        }

        public static LootTable.RarityList GetRarityListFromLootTable(LootTable lootTable, Rarity rarity)
        {
            return lootTable.Entries.Where(entry => entry.Rarity == rarity).FirstOrDefault();
        }

        public static Distribution CreateEmptyDistribution(int hash, string name, float nullChance)
        {
            Distribution distribution = GameObject.Instantiate(Distribution.All.Where(dist => dist.Hash == 49220u).First());
            typeof(HashedGeneralValue<Distribution>).GetField("hash", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(distribution, hash);
            distribution.name = name;
            RegisterDistribution(distribution);
            distribution.GetType().GetField("nullChance", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(distribution, nullChance);
            typeof(Distribution<Distribution, UnityEngine.Object, Distribution.Item, Distribution.FestivityGroup>).GetField("globalMultipliers", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(distribution, new AttributeCurveRange[] { });
            distribution.GetType().GetField("items", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(distribution, new List<Distribution.Item> { });
            distribution.GetType().GetField("festivities", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(distribution, new List<Distribution.FestivityGroup> { });
            return distribution;
        }

        public static void AddToDistribution(Distribution distribution, UnityEngine.Object topic, float baseValue, float noAttributeValue, AttributeCurveRange[] multipliers)
        {
            List<Distribution.Item> items = (List<Distribution.Item>)distribution.GetType().GetField("items", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(distribution);
            Distribution.Item item = new Distribution.Item();
            typeof(Distribution.BaseItem).GetField("topic", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(item, topic);
            typeof(Distribution.BaseItem).GetField("baseValue", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(item, baseValue);
            typeof(Distribution.BaseItem).GetField("noAttributeValue", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(item, noAttributeValue);
            typeof(Distribution.BaseItem).GetField("multipliers", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(item, multipliers);
            items.Add(item);
        }

        public static void RegisterDistribution(Distribution distribution)
        {
            Distribution.CheckItems();
            Dictionary<uint, Distribution> items = (Dictionary<uint, Distribution>)typeof(HashedGeneralValue<Distribution>).GetField("items", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            items.Add(distribution.Hash, distribution);
        }

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }
    }
}