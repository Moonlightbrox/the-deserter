using System;
using UnityEngine;

namespace TheDeserter.Intro
{
    /// <summary>
    /// One still in the intro. Edited on <see cref="IntroSequenceData"/> in the Inspector.
    /// </summary>
    [Serializable]
    public sealed class IntroFrame
    {
        public const float DefaultDurationSeconds = 6f;

        [Tooltip("Full-bleed still. 16:9 artwork is cropped to cover the frame.")]
        public Sprite image;

        [TextArea(2, 4)]
        [Tooltip("Caption shown in the bottom panel.")]
        public string caption;

        [Min(0.1f)]
        [Tooltip("Seconds before this frame advances on its own.")]
        public float durationSeconds = DefaultDurationSeconds;
    }
}
