using System;
using UnityEngine;

namespace DeadAir
{
    // Small content asset: the pinned delivery fills explicit clips, never filename inference.
    [CreateAssetMenu(menuName = "89.4/Home Character Motion")]
    public sealed class HomeCharacterMotion : ScriptableObject
    {
        [Serializable] public sealed class Frame
        {
            public Sprite sprite;
            [Min(.001f)] public float seconds = .12f;
            [Min(0)] public float rootMetres;
        }
        [Serializable] public sealed class Clip
        {
            public Frame[] frames = Array.Empty<Frame>();
            [Min(0)] public float endRootMetres;
            public float Duration
            {
                get { float total = 0; foreach (var frame in frames) total += frame.seconds; return total; }
            }
            public Sprite At(float seconds)
            {
                if (frames.Length == 0) return null;
                foreach (var frame in frames) { if (seconds < frame.seconds) return frame.sprite; seconds -= frame.seconds; }
                return frames[frames.Length - 1].sprite;
            }
            public float RootAt(float seconds)
            {
                if (frames.Length == 0) return 0;
                for (int i = 0; i < frames.Length; i++)
                {
                    var frame = frames[i];
                    float next = i + 1 < frames.Length ? frames[i + 1].rootMetres : endRootMetres;
                    if (seconds < frame.seconds) return Mathf.Lerp(frame.rootMetres, next, seconds / frame.seconds);
                    seconds -= frame.seconds;
                }
                return endRootMetres;
            }
        }
        public string pinnedDelivery;
        public bool allowMirroredLeft;
        public Clip idle = new Clip();
        public Clip entryTurn = new Clip();
        public Clip entryStep = new Clip();
        public Clip walk = new Clip();
        public Clip exitStep = new Clip();
        public Clip exitTurn = new Clip();
    }
}
