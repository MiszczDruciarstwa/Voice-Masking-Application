using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker.SpecialEffects
{
    // https://lcav.gitbook.io/dsp-labs/alien-voice
    public class Alien : Voice
    {
        /// <summary>
        /// Modulation frequency
        /// </summary>
        public float FMOD = 200;
        public int SampleRate = 48000;
        private const float TwoPi = MathF.PI * 2;

        /// <summary>
        /// Sine buffer
        /// </summary>
        private float[] Sine_buffer;
        private int phaseIndex = 0;
        public Alien(
            )
        {
            this.Name = "Alien";
            Sine_buffer = new float[(int)(SampleRate / FMOD)];
            for (int i = 0; i < Sine_buffer.Length; i++)
            {
                Sine_buffer[i] = MathF.Sin(TwoPi * (FMOD / SampleRate) * i);
            }
        }
        public override void Process(Span<float> audioSpan)
        {
            for (int i = 0; i < audioSpan.Length; i++)
            {
                audioSpan[i] *= Sine_buffer[phaseIndex];

                phaseIndex++;
                if (phaseIndex >= Sine_buffer.Length)
                {
                    phaseIndex = 0;
                }
            }
        }
    }

    public class Tremolo : Voice
    {
        /// <summary>
        /// Modulation frequency
        /// </summary>
        public float FMOD = 10;
        public int SampleRate = 48000;
        private const float TwoPi = MathF.PI * 2;

        /// <summary>
        /// Sine buffer
        /// </summary>
        private float[] Sine_buffer;
        private int phaseIndex = 0;
        public Tremolo(
            )
        {
            this.Name = "Tremolo";
            Sine_buffer = new float[(int)(SampleRate / FMOD)];
            for (int i = 0; i < Sine_buffer.Length; i++)
            {
                float rawSine = MathF.Sin(TwoPi * (FMOD / SampleRate) * i);
                Sine_buffer[i] = (rawSine + 1f) * 0.5f;
            }
        }
        public override void Process(Span<float> audioSpan)
        {
            for (int i = 0; i < audioSpan.Length; i++)
            {
                audioSpan[i] *= Sine_buffer[phaseIndex];

                phaseIndex++;
                if (phaseIndex >= Sine_buffer.Length)
                {
                    phaseIndex = 0;
                }
            }
        }
    }

    public class DefaultVoice : Voice
    {
        public DefaultVoice()
        {
            this.Name = "Default";
        }
    }

    public abstract class Voice
    {
        public string Name = "";
        public virtual void Process(Span<float> audioSpan)
        {

        }

        public override string ToString()
        {
            return Name;
        }

        public static Voice FromString(string name)
        {
            return name switch
            {
                "Alien" => new Alien(),
                "Default" => new DefaultVoice(),
                "Tremolo" => new Tremolo(),
                _ => new DefaultVoice(),
            };
        }
    }
}
