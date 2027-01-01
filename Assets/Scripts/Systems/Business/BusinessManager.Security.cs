using UnityEngine;

namespace VampireStudios.Systems.Business
{
    public partial class BusinessManager
    {
        [Header("Security (level 1 upwards)")]
        public SecurityTier[] securityTiers =
        {
            new SecurityTier("CCTV Camera",    300,  "Scares off pickpockets"),
            new SecurityTier("Alarm System",   800,  "Stops most burglars"),
            new SecurityTier("Security Guard", 1800, "Can take on robber gangs"),
            new SecurityTier("Laser Vault",    4000, "Even master thieves struggle")
        };

        [Header("Thieves (level 1 upwards)")]
        public ThiefTier[] thiefTiers =
        {
            new ThiefTier("Pickpocket",   6,  150,  30,  3,  0),
            new ThiefTier("Burglar",      12, 500,  80,  5,  500),
            new ThiefTier("Robber Gang",  20, 1500, 200, 8,  2000),
            new ThiefTier("Master Thief", 30, 5000, 500, 12, 6000)
        };

        public int firstRobberyDay = 3;
        [Range(0, 1)] public float robberyChance = 0.45f;
        [Range(0, 1)] public float extraChancePerQuietNight = 0.2f;
        [Tooltip("Thieves never take you below this, so you can still buy filament")]
        public int coinsThievesCannotTouch = 100;
        [Tooltip("Even when a thief gets away, each security level shrinks the loot")]
        public int lootCutPerSecurityLevel = 10;

        public SecurityTier NextSecurity =>
            data.securityLevel < securityTiers.Length ? securityTiers[data.securityLevel] : null;

        public ThiefTier Thief(int tier) =>
            tier > 0 && tier <= thiefTiers.Length ? thiefTiers[tier - 1] : null;

        public float CatchChance(int thiefTier) => CatchChance(thiefTier, data.securityLevel);

        public float CatchChance(int thiefTier, int securityLevel)
        {
            if (securityLevel <= 0) return 0f;

            int edge = securityLevel - thiefTier;
            return edge >= 1 ? 0.95f : edge == 0 ? 0.8f : edge == -1 ? 0.4f : 0.15f;
        }

        private void ResolveNight(MorningReport report)
        {
            int tier = data.threatTier;
            data.threatTier = 0;

            ThiefTier thief = Thief(tier);
            if (thief == null || data.shopClosed) return;

            report.thiefTier = tier;

            if (data.threatRoll < CatchChance(tier))
            {
                report.night = Night.Caught;
                report.money = thief.bounty;
                data.thievesCaught++;
                Earn(thief.bounty);
                return;
            }

            float kept = 1f - Mathf.Clamp01(data.securityLevel * lootCutPerSecurityLevel / 100f);
            int loot = Mathf.RoundToInt(CurrencySystem.coins * thief.lootPercent / 100f * kept);
            loot = Mathf.Min(loot, thief.maxLoot, Mathf.Max(0, CurrencySystem.coins - coinsThievesCannotTouch));

            report.night = Night.Robbed;
            report.money = loot;
            if (loot <= 0) return;

            data.totalStolen += loot;
            Spend(loot);
        }

        private void ForecastNight()
        {
            data.threatTier = 0;

            int robberyDay = data.lastDay + 1;
            if (data.shopClosed || robberyDay < firstRobberyDay ||
                CurrencySystem.coins <= coinsThievesCannotTouch) return;

            if (Random.value >= robberyChance + data.quietNights * extraChancePerQuietNight)
            {
                data.quietNights++;
                return;
            }

            // Richer and older shops attract stronger thieves.
            int tier = 0;
            for (int i = 0; i < thiefTiers.Length; i++)
                if (robberyDay >= thiefTiers[i].firstDay && CurrencySystem.coins >= thiefTiers[i].minCoins)
                    tier = i + 1;
            if (tier == 0) return;

            while (tier > 1 && Random.value < 0.4f) tier--;

            data.threatTier = tier;
            data.threatRoll = Random.value;
            data.quietNights = 0;
        }

        public void BuySecurity()
        {
            SecurityTier next = NextSecurity;
            if (next == null || !TutorialSystem.isTutorialFinished || !TrySpend(next.cost)) return;

            data.securityLevel++;
            Save();
            SoundManager.PlaySound(SoundType.PurchaseSound);
            GameJuice.Cheer($"{next.name.ToUpper()} INSTALLED!");
        }
    }
}
