namespace VoiceMasker.SpecialEffects
{
    public sealed class BitCrusher
    {
        private int targetBits = 0;
        public int TargetBits { 
            get {
                return targetBits;
            }
            set
            {
                targetBits = value;
                steps = CalculateSteps();
            }
        }
        private readonly int sampleHoldFactor = 4;
        private float steps;
        private float lastCrushedSample = 0.0f;
        private int I;
        public BitCrusher()
        {
            steps = CalculateSteps();
            I = 0;
        }

        public void Apply(Span<float> audioSpan)
        {
            if (targetBits == 0 || targetBits >= 16)
            {
                return;
            }

            for (int i = 0; i < audioSpan.Length; i++)
            {
                if (I == 0)
                {
                    // quantization
                    float quantized = MathF.Round(audioSpan[i] * steps) / steps;
                    lastCrushedSample = Math.Clamp(quantized, -1.0f, 1.0f);
                }
                audioSpan[i] = lastCrushedSample;
                I = (I + 1) % sampleHoldFactor;
            }
        }

        private float CalculateSteps()
        {
            return MathF.Pow(2, targetBits - 1);
        }
    }
}


