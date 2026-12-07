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

        [Tooltip("Optional sprite that fades in over this still. Empty means no overlay.")]
        public Sprite overlay;

        [Min(0f)]
        [Tooltip("Seconds after the still appears before its overlay starts to fade in.")]
        public float overlayDelaySeconds = 1.4f;

        [Min(0.05f)]
        [Tooltip("Seconds the overlay takes to fade from invisible to opaque.")]
        public float overlayFadeSeconds = 0.8f;
    }
}
