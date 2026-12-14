using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

#pragma warning disable IDE0300
#pragma warning disable IDE0090
#pragma warning disable IDE0290

/*
    This file implements Schroeder Reverb algorithm
 */
namespace VoiceMasker.SpecialEffects
{
    
    public sealed class Reverb
    {
        private readonly CombFilter[] CombFilters;
        private readonly AllPassFilter[] AllPassFilters;

        public float Mix { get; set; } = 0.0f;
        private float decay = 0.0f;
        public float Decay { 
            get => decay;

            set {
                decay = value;
                foreach (var filter in CombFilters) 
                {
                    filter.Decay = decay;
                }
            }
        }

        private float damping = 0.0f;
        public float Damping { 
            get => damping;

            set {
                damping = value;
                foreach (var filter in CombFilters)
                {
                    filter.Damping = damping;
                }
            }
        }
        public Reverb(int sampleRate = 48000)
        {
            CombFilters = new CombFilter[] {
                new CombFilter(35, sampleRate),
                new CombFilter(37, sampleRate),
                new CombFilter(41, sampleRate),
                new CombFilter(44, sampleRate),
            };

            AllPassFilters = new AllPassFilter[] {
                new AllPassFilter(5, sampleRate, 0.5f),
                new AllPassFilter(2, sampleRate, 0.5f)
            };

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
                float input = audioSpan[i];
                float wetSum = 0.0f;

                for (int c = 0; c < CombFilters.Length; c++)
                {
                    wetSum += CombFilters[c].Process(input);
                }
                wetSum *= 1f / CombFilters.Length; 

                for (int a = 0; a < AllPassFilters.Length; a++)
                {
                    wetSum = AllPassFilters[a].Process(wetSum);
                }

                audioSpan[i] = (input * (1.0f - Mix)) + (wetSum * Mix);
            }
        }
    }

    class CombFilter
    {
        private readonly float[] buffer;
        private int index;
        private float lastLowPass;

        public float Decay { get; set; }
        public float Damping { get; set; }

        /// <summary>
        /// Creates new instance of comb filter
        /// </summary>
        /// <param name="miliseconds">delay in miliseconds</param>
        /// <param name="sampleRate">Sample rate</param>
        public CombFilter(int miliseconds, int sampleRate = 48000)
        {
            buffer = new float[
                (int)(sampleRate * (miliseconds / 1000.0f))
            ];
        }

        public float Process(float sample)
        {
            float delayed = buffer[index];
            float filtered = delayed * (1.0f - Damping)
                + lastLowPass * Damping;
            lastLowPass = filtered;

            buffer[index] = Math.Clamp(sample + (filtered * Decay), -1.0f, 1.0f);
            index = (index + 1) % buffer.Length;

            return delayed;
        }
    }

    class AllPassFilter
    {
        private readonly float[] buffer;
        private readonly float feedback;
        private int index;

        public AllPassFilter(int bufferSize, float feedback)
        {
            buffer = new float[bufferSize];
            this.feedback = feedback;
        }

        public AllPassFilter(int miliseconds, int sampleRate, float feedback)
        {
            buffer = new float[
                (int)(sampleRate * (miliseconds / 1000.0f))];
            this.feedback = feedback;
        }

        public float Process(float sample)
        {
            float delayed = buffer[index];
            float output = -sample + delayed;

            buffer[index] = Math.Clamp(sample + (delayed * feedback),
                -1.0f, 1.0f);
            index = (index + 1) % buffer.Length;

            return output;
        }
    }
}
