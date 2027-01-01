using UnityEngine;
using UnityEngine.AI;
using VampireStudios.Systems;
using VampireStudios.Systems.Animations;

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
            if (collision.gameObject.CompareTag("ShopDoor"))
            {
                gameObject.transform.localPosition = new Vector3(299.6f, 0.39f, 156.62f);//Swap the npc in shop
                npcMove.MoveToTarget(target);
            }

            if (collision.gameObject.CompareTag("PlayerDesk") || collision.gameObject.CompareTag("WaitingBox"))
            {
                // Ignore other counters the customer bumps into on the way.
                if (collision.collider.transform != target) return;

                if(TutorialSystem.currentTask == Tasks.WaitForCustomer&&!TutorialSystem.isTutorialFinished)
                {
                    TutorialSystem.currentTask++;
                }
                npcMove.StopMoving();
                animationController.PlayNPCIdle();
                gameObject.transform.rotation = Quaternion.Euler(0, -180, 0);
                npcOrder.Order();
            }

        }
        #endregion
    }
}