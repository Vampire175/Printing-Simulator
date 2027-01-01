using UnityEngine;

namespace VampireStudios.Systems.Shop
{
    // Owns the second (worker) counter. Its screen is UpgradeCenter.
    // Must sit on an object that is always active.
    public class ShopExpansion : MonoBehaviour
    {
        private const string OwnedKey = "worker_counter_owned";

        [SerializeField] private GameObject workerCounter;
        [SerializeField] private int price = 500;

        public static bool IsOwned => PlayerPrefs.GetInt(OwnedKey, 0) == 1;
        public int Price => price;

        private void Start()
        {
            if (workerCounter) workerCounter.SetActive(IsOwned);
            else Debug.LogError($"{nameof(ShopExpansion)}: worker counter is missing.", this);
        }

        public void Buy()
        {
            if (IsOwned || !workerCounter || !TutorialSystem.isTutorialFinished || CurrencySystem.coins < price) return;

            PlayerPrefs.SetInt(OwnedKey, 1);
            PlayerPrefs.Save();
            workerCounter.SetActive(true);

            CurrencySystem.instance.UpdateCoins(-price);
            EarningsProfitLossManager.instance.UpdateCosts(price);
            SoundManager.PlaySound(SoundType.PurchaseSound);
            GameJuice.Cheer("SHOP EXPANDED!");
        }

        [ContextMenu("Reset Ownership (testing)")]
        private void ResetOwnership()
        {
            PlayerPrefs.DeleteKey(OwnedKey);
            if (Application.isPlaying && workerCounter) workerCounter.SetActive(false);
        }
    }
}
