using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace VampireStudios.NPC
{
    /// <summary>
    /// Adds life to spawned NPCs: a spawn pop-in, gentle idle sway, walk bounce,
    /// and happy / angry reactions (win animation, hops, shakes, mood tint and pop-up text).
    /// </summary>
    public class NPCPolish : MonoBehaviour
    {
        private Animator animator;
        private NavMeshAgent agent;
        private Transform visualRoot;
        private SkinnedMeshRenderer bodyRenderer;
        private GameObject goodExperience;
        private GameObject badExperience;

        private Vector3 visualBasePos;
        private Quaternion visualBaseRot;
        private Vector3 visualBaseScale;

        private MaterialPropertyBlock propertyBlock;
        private bool reactionStarted;
        private bool isHappy;
        private bool isAngry;
        private float stateTime;
        private float reactionTime = -1f;
        private float spawnTime;
        private const float SpawnDuration = 0.45f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private void Awake()
        {
            animator = GetComponent<Animator>();
            agent = GetComponent<NavMeshAgent>();

            // The skinned character is the visual root; the mood pop-ups are separate children.
            bodyRenderer = GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (bodyRenderer != null)
            {
                visualRoot = bodyRenderer.transform;
                visualBasePos = visualRoot.localPosition;
                visualBaseRot = visualRoot.localRotation;
                visualBaseScale = visualRoot.localScale;
            }
            goodExperience = transform.Find("Good Experience")?.gameObject;
            badExperience = transform.Find("Bad Experience")?.gameObject;
            propertyBlock = new MaterialPropertyBlock();
        }

        private void Start()
        {
            // Spawn pop-in on the character model only (collider and nav agent stay untouched)
            if (visualRoot != null)
            {
                visualRoot.localScale = visualBaseScale * 0.05f;
                spawnTime = 0f;
            }
            if (goodExperience != null) goodExperience.transform.localScale = Vector3.zero;
            if (badExperience != null) badExperience.transform.localScale = Vector3.zero;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            stateTime += dt;

            // 1) Spawn pop-in with a soft bounce
            if (spawnTime < SpawnDuration && visualRoot != null)
            {
                spawnTime += dt;
                float k = Mathf.Clamp01(spawnTime / SpawnDuration);
                float ease = EaseOutBack(k);
                visualRoot.localScale = visualBaseScale * Mathf.LerpUnclamped(0.05f, 1f, ease);
            }

            // 2) Detect mood changes triggered by NPCOrder
            if (!reactionStarted)
            {
                bool happyNow = goodExperience != null && goodExperience.activeSelf;
                bool angryNow = badExperience != null && badExperience.activeSelf;
                if (happyNow || angryNow)
                {
                    reactionStarted = true;
                    isHappy = happyNow && !angryNow;
                    isAngry = angryNow && !happyNow;
                    reactionTime = 0f;
                    StartReaction();
                }
            }

            // 3) Mood reactions + idle life on the character model
            if (visualRoot != null)
            {
                Vector3 pos = visualBasePos;
                Quaternion rot = visualBaseRot;
                Vector3 scale = visualRoot.localScale;

                bool walking = agent != null && agent.enabled && agent.velocity.sqrMagnitude > 0.04f;

                if (isAngry && reactionTime >= 0f)
                {
                    // Fast side-to-side head/body shake and stomp
                    reactionTime += dt;
                    float shake = Mathf.Sin(reactionTime * 26f) * Mathf.Clamp01(1f - reactionTime / 2.5f);
                    rot = visualBaseRot * Quaternion.Euler(0f, 0f, shake * 9f);
                    pos.y += Mathf.Abs(Mathf.Sin(reactionTime * 13f)) * 0.05f;
                    SetTint(new Color(1f, 0.72f, 0.7f, 1f));
                }
                else if (isHappy && reactionTime >= 0f)
                {
                    // Two joyful hops, then a happy sway
                    reactionTime += dt;
                    float hop = Mathf.Abs(Mathf.Sin(reactionTime * 7f)) * Mathf.Clamp01(1f - reactionTime / 1.6f);
                    pos.y += hop * 0.22f;
                    rot = visualBaseRot * Quaternion.Euler(0f, 0f, Mathf.Sin(reactionTime * 7f) * 4f);
                    SetTint(new Color(1f, 0.96f, 0.86f, 1f));
                }
                else if (walking)
                {
                    // Bouncy walk bob that follows the step rhythm
                    pos.y = visualBasePos.y + Mathf.Abs(Mathf.Sin(stateTime * 9f)) * 0.025f;
                    rot = visualBaseRot * Quaternion.Euler(0f, 0f, Mathf.Sin(stateTime * 9f) * 2.5f);
                }
                else
                {
                    // Gentle idle sway: weight shifting side to side
                    float sway = Mathf.Sin(stateTime * 1.7f);
                    rot = visualBaseRot * Quaternion.Euler(0f, 0f, sway * 1.6f);
                    pos.y = visualBasePos.y + Mathf.Abs(sway) * 0.008f;
                }

                visualRoot.localPosition = pos;
                visualRoot.localRotation = rot;
            }

            // 4) Pop-up text bounce ("Good Experience" / "Bad Experience")
            if (reactionTime >= 0f)
            {
                AnimatePopup(goodExperience, isHappy);
                AnimatePopup(badExperience, isAngry);
            }
        }

        private void StartReaction()
        {
            if (animator != null)
            {
                if (isHappy)
                {
                    // Play the built-in win / celebrate clip straight away
                    animator.CrossFadeInFixedTime("Win", 0.12f);
                }
                else if (isAngry)
                {
                    animator.CrossFadeInFixedTime("Locomotion", 0.1f);
                    if (animator != null) animator.SetFloat("Forward", 0f);
                }
            }
        }

        private void AnimatePopup(GameObject popup, bool active)
        {
            if (popup == null) return;
            if (!active)
            {
                popup.transform.localScale = Vector3.zero;
                return;
            }
            float k = Mathf.Clamp01(reactionTime / 0.35f);
            float s = k <= 0f ? 0f : Mathf.LerpUnclamped(0f, 1f, EaseOutBack(k));
            float bob = Mathf.Sin(reactionTime * 4f) * 0.05f;
            popup.transform.localScale = Vector3.one * (s + bob * k);
        }

        private void SetTint(Color tint)
        {
            if (bodyRenderer == null) return;
            bodyRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, tint);
            propertyBlock.SetColor(ColorId, tint);
            bodyRenderer.SetPropertyBlock(propertyBlock);
        }

        private static float EaseOutBack(float t)
        {
            t = Mathf.Clamp01(t);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
