using UnityEngine;
using VampireStudios.Systems.Shop;

namespace VampireStudios.Systems.Business
{
    public partial class BusinessManager
    {
        [Header("Worker levels")]
        public WorkerTier[] workerTiers =
        {
            //             name          cost  wage  20%  50%  100%
            new WorkerTier("Trainee",    0,    50,   30,  40,  30),
            new WorkerTier("Apprentice", 400,  80,   18,  37,  45),
            new WorkerTier("Skilled",    900,  120,  8,   27,  65),
            new WorkerTier("Expert",     2000, 180,  2,   16,  82),
            new WorkerTier("Master",     4500, 260,  0,   5,   95)
        };

        private int WorkerIndex => Mathf.Clamp(data.workerLevel, 0, workerTiers.Length - 1);
        public WorkerTier CurrentWorker => workerTiers[WorkerIndex];
        public WorkerTier NextWorker =>
            WorkerIndex + 1 < workerTiers.Length ? workerTiers[WorkerIndex + 1] : null;

        // Called by PrintModelForWorker for every finished print.
        public static int RollWorkerAccuracy()
        {
            if (!instance) return 100;

            WorkerTier tier = instance.CurrentWorker;
            int roll = Random.Range(0, tier.Total);
            if (roll < tier.weight20) return 20;
            return roll < tier.weight20 + tier.weight50 ? 50 : 100;
        }

        public void UpgradeWorker()
        {
            WorkerTier next = NextWorker;
            if (next == null || !ShopExpansion.IsOwned || !TrySpend(next.upgradeCost)) return;

            data.workerLevel++;
            Save();
            SoundManager.PlaySound(SoundType.PurchaseSound);
            GameJuice.Cheer($"WORKER IS NOW {next.name.ToUpper()}!");
        }
    }
}
