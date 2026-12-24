using UnityEngine;

namespace VampireStudios.Player
{
    public class ModelLogic : MonoBehaviour
    {
        public Transform playerHand;
        public string orderDetailsonModel;
        public int time, quality;
        public int accuracy = 100; // 0-100: how closely this model matches the order
        public void PickupModel()
        {
            gameObject.transform.position = playerHand.position;
            gameObject.transform.rotation = playerHand.rotation;
            gameObject.transform.SetParent(playerHand);
        }
    }
}