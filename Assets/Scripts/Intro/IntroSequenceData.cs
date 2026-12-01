using System.Collections.Generic;
using UnityEngine;

namespace TheDeserter.Intro
{
    /// <summary>
    /// Ordered intro stills. Art, captions, and timing are edited here, not in code.
    /// </summary>
    [CreateAssetMenu(
        fileName = "IntroSequenceData",
        menuName = "The Deserter/Intro Sequence Data",
        order = 0)]
    public sealed class IntroSequenceData : ScriptableObject
    {
        [SerializeField] List<IntroFrame> frames;

        public int FrameCount => frames == null ? 0 : frames.Count;

        public IntroFrame GetFrame(int index)
        {
            return frames[index];
        }
    }
}
