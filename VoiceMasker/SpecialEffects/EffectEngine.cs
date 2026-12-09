using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker.SpecialEffects
{
    public sealed class EffectEngine
    {
        public readonly Reverb reverb;
        public readonly RingModulator ringModulator;
        public readonly Echo echo;
        public readonly BitCrusher bitCrusher;
        public Voice CurrentVoice;
        public int SampleRate = 48000;
        public EffectEngine()
        {
            reverb = new();
            ringModulator = new(SampleRate);
            bitCrusher = new();
            echo = new Echo();
            CurrentVoice = new DefaultVoice();
        }

        public EffectEngine(int samplerate)
        {
            SampleRate = samplerate;
            reverb = new();
            ringModulator = new(SampleRate);
            bitCrusher = new();
            echo = new Echo();
            CurrentVoice = new DefaultVoice();  
        }

        /// <summary>
        /// Applies effects to audio
        /// </summary>
        /// <param name="audioSpan">Audio span</param>
        public void Process(Span<float> audioSpan)
        {
            CurrentVoice.Process(audioSpan);

            ringModulator.RingModulation(audioSpan);
            bitCrusher.Apply(audioSpan);
            echo.Process(audioSpan);
            reverb.Apply(audioSpan);
        }

        #region Methods
        /// <summary>
        /// Applies preset to engine
        /// </summary>
        /// <param name="preset">Reference to preset</param>
        public void ApplyPreset(VoicePreset preset)
        {
            reverb.Mix = (float)preset.Reverb_Mix;
            reverb.Decay = (float)preset.Reverb_Decay;
            reverb.Damping = (float)preset.Reverb_Damping;
            ringModulator.TargetCarrierFreq = (float)preset.Ring_Frequency;
            bitCrusher.TargetBits = (int)preset.Bit_Crush;
            echo.FeedBack = (float)preset.Echo;
            CurrentVoice = preset.Preset_Voice;
        }

        public void SetReverb_Mix(float mixRatio)
        {
            reverb.Mix = mixRatio;
        }

        public void SetReverb_Decay(float decayRatio)
        {
            reverb.Decay = decayRatio;
        }

        public void SetReverb_Damping(float dampingRatio) 
        {
            reverb.Damping = dampingRatio;
        }

        public void SetRingFrequency(float frequency) 
        {
            ringModulator.TargetCarrierFreq = frequency;
        }

        public void SetBits(int bits)
        {
            bitCrusher.TargetBits = bits;
        }

        public void SetEcho_Feedback(float feedback)
        {
            echo.FeedBack = feedback;
        }

        #endregion
    }
}
