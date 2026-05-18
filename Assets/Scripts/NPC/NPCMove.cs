using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.ThirdPerson;

namespace VampireStudios.NPC.Movement
{
    public class NPCMove : MonoBehaviour
    {
        [SerializeField] private Transform target;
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
                else
                {
                    character.Move(Vector3.zero, false, false);
            }
        }

        // Update is called once per frame
        void Update()
        {
            MoveToTarget(target);
        }
    }
}