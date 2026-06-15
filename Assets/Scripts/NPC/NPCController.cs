using UnityEngine;
using VampireStudios.Systems.Animations;
using VampireStudios.Systems.Shop;


namespace VampireStudios.NPC
{
    
    public class NPCController : MonoBehaviour
    {
        #region Variables
        private NPCMove npcMove;
        public Transform target;
        private AnimationController animationController;
        private NPCOrder npcOrder;
        #endregion

        #region Unity Methods
        private void Start()
        {
            npcMove = GetComponent<NPCMove>();
            animationController = GetComponent<AnimationController>();
            npcOrder=GetComponent<NPCOrder>();
                
        }

        private void Update()
        {
            if (target != null)
            {
                npcMove.MoveToTarget(target);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if(collision.gameObject.CompareTag("ShopDoor"))
            {
                gameObject.transform.localPosition = new Vector3(299.6f, 0.39f, 156.62f);//Swap the npc in shop
                npcMove.MoveToTarget(target);   
            }

            if (collision.gameObject == target.gameObject)
            {
                    npcMove.StopMoving();
                animationController.PlayNPCIdle();
                gameObject.transform.rotation = Quaternion.Euler(0, -180, 0);
                if (target.gameObject.GetComponent<WaitingBox>().priority != 0)
                {
                    //This means the NPC is waiting so we will not give them an order until they are at the front of the queue
                }
                else
                {
                    npcOrder.Order();
                    
                }
            }
        }
        #endregion
    }
}