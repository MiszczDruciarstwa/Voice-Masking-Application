using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
    This file implements Schroeder Reverb algorithm
 */
namespace VoiceMasker.SpecialEffects
{
    public class Reverb
    {
        private readonly float[] delayBuffer;
        private int delayIndex;
        private float lastLowPassOutput;

        public float Mix { get; set; } = 0.0f;       // 0.0 (dry), 1.0 (wet)
        public float Decay { get; set; } = 0.0f;     // feedback
        public float Damping { get; set; } = 0.0f; // Tłumienie wysokich tonów (0.0 = brak, 1.0 = maks)
        public Reverb(int delayMilliseconds = 80, int sampleRate = 48000)
        {
            int bufferSize = (int)(sampleRate * (delayMilliseconds / 1000.0f));
            delayBuffer = new float[bufferSize];
        }
        
        /// <summary>
        /// Applies reverb effect to audio span
        /// </summary>
        /// <param name="audioSpan">Audio span</param>
        public void Apply(Span<float> audioSpan)
        {
            if (Mix == 0.0f) return;
            int sampleCount = audioSpan.Length;

            for (int i = 0; i < sampleCount; i++)
            {
                int currentOffset = i;
                float inputSample = audioSpan[currentOffset];

                float delayedSample = delayBuffer[delayIndex];

                float filteredDelayed = delayedSample * (1 - Damping) + lastLowPassOutput * Damping;
                lastLowPassOutput = filteredDelayed;

                float mixToDelay = inputSample + (filteredDelayed * Decay);

                delayBuffer[delayIndex] = Math.Clamp(mixToDelay, -1.0f, 1.0f);

                delayIndex = (delayIndex + 1) % delayBuffer.Length;

                audioSpan[currentOffset] = (inputSample * (1.0f - Mix)) + (delayedSample * Mix);
            }
        }
    }
}
