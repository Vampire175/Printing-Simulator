using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using VampireStudios.Systems.Shop;

namespace VampireStudios.Systems
{
    public class GetFilamentPriceUI : MonoBehaviour
    {
        [SerializeField] private bool pla, plaplus, abs, petg, tpu;

        private void Update()
        {
            if (pla)
            {
                gameObject.GetComponent<Text>().text = $"Current Price : ${PriceManager.GetPrice("PLA").ToString()}";
            }
            if (plaplus)
            {
                gameObject.GetComponent<Text>().text = $"Current Price : ${PriceManager.GetPrice("PLA+").ToString()}";
            }
            if (abs)
            {
                gameObject.GetComponent<Text>().text = $"Current Price : ${PriceManager.GetPrice("ABS").ToString()}";
            }
            if (petg)
            {
                gameObject.GetComponent<Text>().text = $"Current Price : ${PriceManager.GetPrice("PETG").ToString()}";
            }
            if (tpu)
            {
                gameObject.GetComponent<Text>().text = $"Current Price : ${PriceManager.GetPrice("TPU").ToString()}";
            }
            }
    }
}