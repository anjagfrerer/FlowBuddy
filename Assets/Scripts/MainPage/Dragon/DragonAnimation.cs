using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Dragon/DragonAnimation")]
public class DragonAnimation : ScriptableObject
{
    [System.Serializable]
    public class Frame
    {
        public DragonAnimationFrames dragonAnimationFrames;
        public double duration = 0.1;
    }

    public List<Frame> frames;
}