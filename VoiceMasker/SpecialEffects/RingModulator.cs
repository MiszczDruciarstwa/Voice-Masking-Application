using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker.SpecialEffects
{
    public sealed class RingModulator
    {
        private double phase = 0.0;
        private double currentCarrierFreq = 100.0;
        public double TargetCarrierFreq = 0.0;
        public int SampleRate;
        private float v0 = 0f, v1 = 0f;
        public RingModulator(int samplerate)
        {
            SampleRate = samplerate;
        }

        private const double TwoPi = 2.0 * Math.PI;

        /// <summary>
        /// Performs ring modulation
        /// </summary>
        /// <param name="buffer">audio Span</param>
        public void RingModulation(Span<float> buffer)
        {
            if(TargetCarrierFreq == 0.0)
            {
                return;
            }

            int samplesRecorded = buffer.Length;
            for (int i = 0; i < samplesRecorded; i++)
            {
                float inputSample = buffer[i];

                currentCarrierFreq += (TargetCarrierFreq - currentCarrierFreq) * 0.005;

                double carrier = Math.Sin(phase);
                phase += (TwoPi * currentCarrierFreq) / SampleRate;
                if (phase > TwoPi) phase -= TwoPi;

                float modulatedSample = (float)(inputSample * carrier);

                v0 = (0.7f * v0) + (0.3f * modulatedSample); // Low-Pass
                v1 = (0.8f * v1) + (0.2f * (v0 - v1)); // High-Pass

                buffer[i] = v1 * 1.5f; // Small output gain
            }
        }
    }
}
