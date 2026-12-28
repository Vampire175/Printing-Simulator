using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.SaveAndReadFiles;


namespace VampireStudios.NPC
{
    public class RatingSystem : MonoBehaviour
    {
        public int rating = 0;
        public Text ratingText;
        public void Rate(bool orderDetailsCorrect, int printingTime, int printingQuality, int accuracy = 100)
        {
            #region Order Details
            if (orderDetailsCorrect)
            {
                TinySauce.OnUpgradeEvent("RatingIncreased", rating);
                rating += 20;
                #region Time Basis
                if (printingTime == 60)
                {
                    rating += 0;
                }
                else if (printingTime == 40)
                {
                    rating += 10;
                }
                else
                {
                    rating += 30;
                }
                #endregion
                #region Quality
                if (printingQuality == 1)
                {
                    rating += 16;
                }
                else if (printingQuality == 2)
                {
                    rating += 32;
                }
                else
                {
                    rating += 50;
                }
                #endregion
                // The customer judges the model: lower accuracy, lower rating
                rating = Mathf.RoundToInt(rating * Mathf.Clamp(accuracy, 0, 100) / 100f);
            }
            else
            {
                TinySauce.OnUpgradeEvent("RatingDecreased", rating);
                if (int.Parse(ratingText.text) >= 100)
                {
                    rating -= 100;
                }
                else
                {
                    rating = 0;
                }
            }
            #endregion




            ratingText.text = $"{int.Parse(ratingText.text) + rating}";

            RatingSaveManager.instance.SaveRating();
        }
    }
}