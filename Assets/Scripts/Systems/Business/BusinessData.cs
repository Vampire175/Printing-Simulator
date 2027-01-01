using System;
using UnityEngine;

namespace VampireStudios.Systems.Business
{
    [Serializable]
    public class WorkerTier
    {
        public string name;
        public int upgradeCost, dailyWage;
        [Tooltip("Relative chances of a 20%, 50% or 100% accurate print")]
        public int weight20, weight50, weight100;

        public WorkerTier() { }
        public WorkerTier(string name, int cost, int wage, int w20, int w50, int w100)
        {
            this.name = name; upgradeCost = cost; dailyWage = wage;
            weight20 = w20; weight50 = w50; weight100 = w100;
        }

        public int Total => Mathf.Max(1, weight20 + weight50 + weight100);
        public int AverageAccuracy => (weight20 * 20 + weight50 * 50 + weight100 * 100) / Total;
        public int UnhappyPercent => weight20 * 100 / Total;
    }

    [Serializable]
    public class SecurityTier
    {
        public string name, description;
        public int cost;

        public SecurityTier() { }
        public SecurityTier(string name, int cost, string description)
        {
            this.name = name; this.cost = cost; this.description = description;
        }
    }

    [Serializable]
    public class ThiefTier
    {
        public string name;
        public int lootPercent, maxLoot, bounty;
        [Tooltip("Earliest day and smallest balance that attract this thief")]
        public int firstDay, minCoins;

        public ThiefTier() { }
        public ThiefTier(string name, int lootPercent, int maxLoot, int bounty, int firstDay, int minCoins)
        {
            this.name = name; this.lootPercent = lootPercent; this.maxLoot = maxLoot;
            this.bounty = bounty; this.firstDay = firstDay; this.minCoins = minCoins;
        }
    }

    // Everything that is saved.
    [Serializable]
    public class BusinessData
    {
        public int lastDay, nextBillDay;
        public int billAmount, billElectricity, billWages, billLateFee, billDueDay;
        public bool shopClosed;
        public int wagesOwed, onTimeStreak, loanOwed;
        public int workerLevel;                 // 0 = first worker tier
        public int securityLevel;               // 0 = no security
        public int threatTier, quietNights;     // tonight's thief, 0 = none
        public float threatRoll;                // rolled early so restarting can't change the result
        public int thievesCaught, totalStolen;
    }

    public enum Night { Quiet, Caught, Robbed }

    public class MorningReport
    {
        public Night night;
        public int thiefTier, money;
        public bool newBill, justClosed;
    }
}
