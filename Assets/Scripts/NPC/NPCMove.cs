using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.ThirdPerson;

namespace VampireStudios.NPC
{
    public class NPCMove : MonoBehaviour
    {
        private NavMeshAgent agent;
        private ThirdPersonCharacter character;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            character = GetComponent<ThirdPersonCharacter>();
        }

        public void MoveToTarget(Transform target)
        {
            agent.SetDestination(target.position);
                if (agent.remainingDistance > agent.stoppingDistance)
                {
                    character.Move(agent.desiredVelocity, false, false);
                
                }
                
        }

        public void StopMoving()
        {
            agent.isStopped = true;
            character.Move(Vector3.zero, false, false);
        }


    }
}