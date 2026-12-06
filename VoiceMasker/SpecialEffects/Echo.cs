using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker.SpecialEffects
{
    public sealed class Echo
    {
        private readonly float[] delayBuffer;
        public float FeedBack = 0.0f;
        private int DelayIndex = 0;
        private int BufferSize = 0;
        public Echo(int delayMilliseconds = 80, int sampleRate = 48000) 
        {
            int bufferSize = (int)(sampleRate * (delayMilliseconds / 1000.0f));
            BufferSize = bufferSize;
            delayBuffer = new float[bufferSize];
        }

        /// <summary>
        /// Applies echo to audio span
        /// </summary>
        /// <param name="audioSpan">Samples</param>
        public void Process(Span<float> audioSpan)
        {
            if (FeedBack == 0.0f) 
            {
                return;
            }
            DelayIndex = 0;
            for (int i = 0; i < audioSpan.Length; i++) 
            {
                float delayedSample = delayBuffer[DelayIndex];
                float outputSample = audioSpan[i] + FeedBack * delayedSample;

                delayBuffer[DelayIndex] = outputSample;
                DelayIndex = (DelayIndex + 1) % BufferSize;

                audioSpan[i] = outputSample;
            }
        }
    }
}
