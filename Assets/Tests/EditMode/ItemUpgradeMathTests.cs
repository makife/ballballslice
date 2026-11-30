using BallBallSlice.Equipment;
using NUnit.Framework;

namespace BallBallSlice.Tests.EditMode
{
    public class ItemUpgradeMathTests
    {
        [Test]
        public void RarityMultiplier_IncreasesWithRarity()
        {
            var common = ItemUpgradeMath.RarityMultiplier(ItemRarity.Common);
            var rare = ItemUpgradeMath.RarityMultiplier(ItemRarity.Rare);
            var epic = ItemUpgradeMath.RarityMultiplier(ItemRarity.Epic);
            var legendary = ItemUpgradeMath.RarityMultiplier(ItemRarity.Legendary);

            Assert.Less(common, rare);
            Assert.Less(rare, epic);
            Assert.Less(epic, legendary);
        }

        [Test]
        public void FragmentsNeededForLevel_GrowsWithTargetLevel()
        {
            var level1 = ItemUpgradeMath.FragmentsNeededForLevel(5, 1);
            var level5 = ItemUpgradeMath.FragmentsNeededForLevel(5, 5);

            Assert.Greater(level5, level1);
        }

        [Test]
        public void CoinCostForLevel_GrowsWithTargetLevel()
        {
            var level1 = ItemUpgradeMath.CoinCostForLevel(20, 1, ItemRarity.Common);
            var level10 = ItemUpgradeMath.CoinCostForLevel(20, 10, ItemRarity.Common);

            Assert.Greater(level10, level1);
        }

        [Test]
        public void CoinCostForLevel_HigherRarityCostsMoreAtSameLevel()
        {
            var common = ItemUpgradeMath.CoinCostForLevel(20, 3, ItemRarity.Common);
            var legendary = ItemUpgradeMath.CoinCostForLevel(20, 3, ItemRarity.Legendary);

            Assert.Greater(legendary, common);
        }
    }
}
