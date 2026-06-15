using SHG.AnimatorCoder;
using UnityEngine;

namespace VampireStudios.Systems.Animations
{
    public class AnimationController : AnimatorCoder
    {

        private void Start()
        {
            Initialize();
        }
        public override void DefaultAnimation(int layer)
        {
            Play(new(SHG.AnimatorCoder.Animations.IDLE));
        }

        public void PlayNPCIdle()
        {
                       Play(new(SHG.AnimatorCoder.Animations.IDLE));
        }
    }
}