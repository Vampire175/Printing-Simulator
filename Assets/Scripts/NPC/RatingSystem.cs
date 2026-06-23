
using UnityEngine;
using UnityEngine.UI;


namespace VampireStudios.NPC
{
    public class RatingSystem : MonoBehaviour
    {
        public int rating = 0;
        public Text ratingText;
        public void Rate(bool orderDetailsCorrect,int printingTime,int printingQuality)
        {
            #region Order Details
            if (orderDetailsCorrect)
            {
                rating += 20;
                #region Time Basis
                if (printingTime >= 60)
                {
                    rating += 0;
                }
                if (printingTime == 40)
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
                if (printingTime == 2)
                {
                    rating += 32;
                }
                else
                {
                    rating += 50;
                }
                #endregion
            }
            else
            {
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

            
            if(int.Parse(ratingText.text) >= 0)
            {
                rating = 0;
            }
            

            ratingText.text = $"{int.Parse(ratingText.text)+rating}";
            Destroy(gameObject);
        }
    }
}