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

        private float CalculateSteps()
        {
            return MathF.Pow(2, targetBits - 1);
        }

        public void Apply(Span<float> audioSpan)
        {
            if(targetBits == 0)
            {
                return;
            }

            for(int i = 0; i < audioSpan.Length; i++) 
            {
                float output = audioSpan[i];
                // Downsampling
                if (I % sampleHoldFactor != 0 && I > 0)
                {
                    output = lastCrushedSample;
                }

                // Quantization
                if (targetBits < 16)
                {
                    output = MathF.Round(output * steps) / steps;
                }

                lastCrushedSample = output;
                I++;
                audioSpan[i] = output;
            }
        }
    }
}


