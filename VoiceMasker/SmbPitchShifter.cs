/*
    This file is a implementation of SMB Pitch Shifter in C#
    Blog: https://blogs.zynaptiq.com/bernsee/pitch-shifting-using-the-ft/
    Source code: https://blogs.zynaptiq.com/bernsee/repo/smbPitchShift.cpp
    24.10.2026
 */

using System;
using System.Diagnostics;

namespace VoiceMasker
{
    public sealed class SmbPitchShifter
    {
        private const int MAX_FRAME_LENGTH = 16000;

        /// <summary>
        /// Temporary input buffer
        /// </summary>
        private readonly float[] gInFIFO = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Temporary output buffer
        /// </summary>
        private readonly float[] gOutFIFO = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Main working array
        /// </summary>
        private readonly float[] gFFTworksp = new float[2 * MAX_FRAME_LENGTH];

        private readonly float[] gLastPhase = new float[MAX_FRAME_LENGTH / 2 + 1];
        private readonly float[] gSumPhase = new float[MAX_FRAME_LENGTH / 2 + 1];

        /// <summary>
        /// Output accumulator
        /// </summary>
        private readonly float[] gOutputAccum = new float[2 * MAX_FRAME_LENGTH];

        /// <summary>
        /// Analysis frequency array
        /// </summary>
        private readonly float[] gAnaFreq = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Analysis magnitude array
        /// </summary>
        private readonly float[] gAnaMagn = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Array of frequencies after pitch shifting
        /// </summary>
        private readonly float[] gSynFreq = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Array of magnitudes after pitch shifting
        /// </summary>
        private readonly float[] gSynMagn = new float[MAX_FRAME_LENGTH];

        /// <summary>
        /// Temporary magnitude array
        /// </summary>
        private readonly float[] tempMagnBuffer;

        /// <summary>
        /// Main iterator
        /// </summary>
        private long gRover = 0;

        private float _smoothPitch = 1.0f;
        private readonly Random phaseRand = new Random();
        
        /// <summary>
        /// Array of precalculated windows
        /// </summary>
        readonly double[] WindowBuffer = new double[MAX_FRAME_LENGTH];
        private long FFTFrameSize { get; set; }
        #pragma warning disable
        public SmbPitchShifter(long fftFrameSize)
        {
            FFTFrameSize = fftFrameSize;
            // Calculating array of windows
            for (long k = 0; k < fftFrameSize; k++)
            {
                double window = -.5 * Math.Cos(2.0 * Math.PI * (double)k / (double)fftFrameSize) + .5;
                WindowBuffer[k] = window;
            }

            tempMagnBuffer = new float[fftFrameSize/2 + 1];
        }
#pragma warning restore
        /// <summary>
        /// Changes pitch of samples
        /// </summary>
        /// <param name="pitchShift">Pitch shift factor (0.5 - 2.0)</param>
        /// <param name="numSampsToProcess">Count of samples</param>
        /// <param name="formantShift">Formant shift factor</param>
        /// <param name="osamp">Oversampling factor</param>
        /// <param name="sampleRate">Sample rate</param>
        /// <param name="data">Samples span</param>
        public void PitchShift(
            float pitchShift, long numSampsToProcess, float formantShift,
            long osamp, float sampleRate, Span<float> data)
        {
            double window;
            long i, k;
            long fftFrameSize = FFTFrameSize;

            //Half of frame size
            long fftFrameSize2 = fftFrameSize / 2;

            // Step size
            long stepSize = fftFrameSize / osamp;

            // Frequency per bin
            double freqPerBin = sampleRate / (double)fftFrameSize;
            double expct = 2.0 * Math.PI * (double)stepSize /
                (double)fftFrameSize;

            // latency in samples
            long inFifoLatency = fftFrameSize - stepSize;

            if (gRover == 0) gRover = inFifoLatency;

            for (i = 0; i < numSampsToProcess; i++)
            {
                // Collecting samples
                gInFIFO[gRover] = data[(int)i];
                data[(int)i] = gOutFIFO[gRover - inFifoLatency];
                gRover++;

                // Checks if we have enough data
                if (gRover < fftFrameSize)
                {
                    // In case we don't have enough data.
                    continue;
                }

                gRover = inFifoLatency;

                // Windowing
                for (k = 0; k < fftFrameSize; k++)
                {
                    window = WindowBuffer[k];
                    gFFTworksp[2 * k] = (float)(gInFIFO[k] * window);
                    gFFTworksp[2 * k + 1] = 0.0F;
                }

                ShortTimeFourierTransform(gFFTworksp, fftFrameSize, -1);

                Analysis(fftFrameSize2, freqPerBin, osamp, expct);

                SmoothPitch(pitchShift, fftFrameSize2);

                ShiftFormants(fftFrameSize2, formantShift);

                if (Math.Abs(timbreShift) > 0.01f)
                {
                    TimbreShift(fftFrameSize2);
                }
              
                // Clearing buffers
                Array.Clear(gSynMagn, 0, (int)fftFrameSize);
                Array.Clear(gSynFreq, 0, (int)fftFrameSize);

                PitchShiftInternal(fftFrameSize2);

                Synthesis(fftFrameSize2, freqPerBin, osamp, expct);

                //
                for (k = fftFrameSize + 2; k < 2 * fftFrameSize; k++)
                    gFFTworksp[k] = 0.0F;

                // inverse STFT
                ShortTimeFourierTransform(gFFTworksp, fftFrameSize, 1);

                // Output accumulation
                for (k = 0; k < fftFrameSize; k++)
                {
                    window = WindowBuffer[k];
                    gOutputAccum[k] += (float)(2.0 * window *
                        gFFTworksp[2 * k] / (fftFrameSize2 * osamp));
                }
 
                for (k = 0; k < stepSize; k++) 
                {
                    gOutFIFO[k] = gOutputAccum[k];
                }

                Array.Copy(gOutputAccum, stepSize, gOutputAccum, 0,
                    fftFrameSize - stepSize);
                Array.Clear(gOutputAccum, (int)(fftFrameSize - stepSize), (int)stepSize);
                Array.Copy(gInFIFO, stepSize, gInFIFO, 0, inFifoLatency);
            }
        }

        /// <summary>
        /// Performs pitch shifting
        /// </summary>
        /// <param name="fftFrameSize2">Half of frame size</param>
        private void PitchShiftInternal(long fftFrameSize2)
        {
            long index;
            for (long k = 0; k <= fftFrameSize2; k++)
            {
                index = (long)(k * _smoothPitch);

                if (index <= fftFrameSize2)
                {
                    gSynMagn[index] += gAnaMagn[k];
                    gSynFreq[index] = gAnaFreq[k] * _smoothPitch;
                }
            }
        }

        /// <summary>
        /// Timbre shift factor
        /// </summary>
        public float timbreShift = 0.0f;

        /// <summary>
        /// Shifts formants and changes timbre
        /// </summary>
        /// <param name="fftFrameSize2">Half of frame size</param>
        /// <param name="formantShift">Formant shift factor</param>
        private void ShiftFormants(long fftFrameSize2, float formantShift)
        {
            Array.Copy(gAnaMagn, tempMagnBuffer, (int)(fftFrameSize2 + 1));
            Array.Clear(gAnaMagn, 0, (int)(fftFrameSize2 + 1));

            double warpPower = 0.95;

            for (long k = 0; k <= fftFrameSize2; k++)
            {
                float magnitude = tempMagnBuffer[k];
                if (magnitude < 0.001f) continue; // Skips noise

                // Normalizes frequency into 0.0-1.0 range
                double normalizedBin = (double)k / fftFrameSize2;

                // mcadams warp
                // target bin
                double targetBin = Math.Pow(normalizedBin, warpPower)
                    * fftFrameSize2 * formantShift;

                long idxLeft = (long)Math.Floor(targetBin);
                long idxRight = idxLeft + 1;

                float fraction = (float)(targetBin - idxLeft);

                // Smooths out unwanted deformations
                if (idxLeft >= 0 && idxLeft <= fftFrameSize2)
                {
                    gAnaMagn[idxLeft] += magnitude * (1f - fraction);
                }

                if (idxRight >= 0 && idxRight <= fftFrameSize2)
                {
                    gAnaMagn[idxRight] += magnitude * fraction;
                }
            }
        }

        /// <summary>
        /// Performs timbre shift
        /// </summary>
        /// <param name="fftFrameSize2">Half of frame size</param>
        private void TimbreShift(long fftFrameSize2)
        {
            for (long k = 1; k <= fftFrameSize2; k++)
            {
                // bin position
                float normalizedPos = (float)k / fftFrameSize2;

                // tilt
                float tilt = (normalizedPos - 0.3f) *
                    timbreShift * 1.5f;

                // gain
                float gainMultiplier = Math.Clamp(1.0f + tilt,
                    0.4f, 2.2f);

                gAnaMagn[k] *= gainMultiplier;
            }
        }

        /// <summary>
        /// Performs analysis step. Converts complex numbers into 
        /// frequencies and magnitudes
        /// </summary>
        /// <param name="fftFrameSize2">Half of frame size</param>
        /// <param name="freqPerBin"></param>
        /// <param name="osamp">Oversampling factor</param>
        /// <param name="expct"></param>
        private void Analysis(long fftFrameSize2, double freqPerBin,
            long osamp, double expct)
        {
            double magn, real, imag, phase, tmp;
            long qpd;

            for (long k = 0; k <= fftFrameSize2; k++)
            {
                real = gFFTworksp[2 * k];
                imag = gFFTworksp[2 * k + 1];

                magn = 2.0 * Math.Sqrt(real * real + imag * imag);
                phase = Math.Atan2(imag, real);

                tmp = phase - gLastPhase[k];
                gLastPhase[k] = (float)phase;

                tmp -= (double)k * expct;
                qpd = (long)(tmp / Math.PI);
                if (qpd >= 0) qpd += qpd & 1;
                else qpd -= qpd & 1;
                tmp -= Math.PI * (double)qpd;

                tmp = osamp * tmp / (2.0 * Math.PI);
                tmp = (double)k * freqPerBin + tmp * freqPerBin;

                gAnaMagn[k] = (float)magn;
                gAnaFreq[k] = (float)tmp;
            }
        }
        
        /// <summary>
        /// Performs synthesis step. It's a inverse analysis step
        /// </summary>
        /// <param name="fftFrameSize2">Half of frame size</param>
        /// <param name="freqPerBin"></param>
        /// <param name="osamp">Oversampling factor</param>
        /// <param name="expct"></param>
        private void Synthesis(long fftFrameSize2,
            double freqPerBin,
            long osamp,
            double expct
            )
        {
            double magn, phase, tmp;

            for (long k = 0; k <= fftFrameSize2; k++)
            {
                magn = gSynMagn[k];
                tmp = gSynFreq[k];

                tmp -= (double)k * freqPerBin;
                tmp /= freqPerBin;
                tmp = 2.0 * Math.PI * tmp / osamp;
                tmp += (double)k * expct;

                gSumPhase[k] += (float)tmp;
                phase = gSumPhase[k];

                // phase wrapping
                if (phase > Math.PI)
                {
                    phase -= 2.0 * Math.PI * Math.Floor((phase + Math.PI) / (2.0 * Math.PI));
                }
                else if (phase < -Math.PI)
                {
                    phase += 2.0 * Math.PI * Math.Floor((-phase + Math.PI) / (2.0 * Math.PI));
                }
                gSumPhase[k] = (float)phase;
                
                // adds jittering when pitch < 0.95
                if (_smoothPitch < 0.95f && magn > 0.005)
                {
                    double jitter = (phaseRand.NextDouble() * 2.0 - 1.0) * 0.12;
                    phase += jitter;
                }

                gFFTworksp[2 * k] = (float)(magn * Math.Cos(phase));
                gFFTworksp[2 * k + 1] = (float)(magn * Math.Sin(phase));
            }
        }

        /// <summary>
        /// Smooths out the pitch. Detects letters like "s"
        /// </summary>
        /// <param name="pitchShift">Pitch shift factor</param>
        /// <param name="fftFrameSize2">Half of frame size</param>
        private void SmoothPitch(float pitchShift, long fftFrameSize2)
        {
            // Noise detection
            double lowEnergy = 0;
            double highEnergy = 0;

            for (long k = 0; k <= fftFrameSize2; k++)
            {
                if (k < fftFrameSize2 / 6)
                    lowEnergy += gAnaMagn[k];
                else if (k > fftFrameSize2 / 2)
                    highEnergy += gAnaMagn[k];
            }

            float targetPitch = pitchShift;
            if (highEnergy > lowEnergy * 1.5 && pitchShift < 1.0f)
            {
                targetPitch = 1.0f;
            }

            _smoothPitch = (_smoothPitch * 0.8f) + (targetPitch * 0.2f);
        }

        /// <summary>
        /// Performs STFT on buffer
        /// </summary>
        /// <param name="fftBuffer">Buffer to transform</param>
        /// <param name="fftFrameSize">Size of STFT frame</param>
        /// <param name="sign">if value is -1 STFT will be performed.
        /// If value is 1
        /// inverse STFT will be performed instead</param>
        public static void ShortTimeFourierTransform(
            float[] fftBuffer,
            long fftFrameSize,
            long sign)
        {
            for (long num = 2L; num < 2 * fftFrameSize - 2; num += 2)
            {
                long num2 = 2L; long num3 = 0L;
                while (num2 < 2 * fftFrameSize)
                {
                    if ((num & num2) != 0L) num3++;
                    num3 <<= 1; num2 <<= 1;
                }
                if (num < num3)
                {
                    float num4 = fftBuffer[num];
                    fftBuffer[num] = fftBuffer[num3];
                    fftBuffer[num3] = num4;
                    num4 = fftBuffer[num + 1];
                    fftBuffer[num + 1] = fftBuffer[num3 + 1];
                    fftBuffer[num3 + 1] = num4;
                }
            }

            long num5 = (long)(Math.Log(fftFrameSize) / Math.Log(2.0) + 0.5);
            long num6 = 0L; long num7 = 2L;
            for (; num6 < num5; num6++)
            {
                num7 <<= 1;
                long num8 = num7 >> 1;
                float num9 = 1f; float num10 = 0f;
                float num11 = MathF.PI / (float)(num8 >> 1);
                float num12 = (float)Math.Cos(num11);
                float num13 = (float)((double)sign * Math.Sin(num11));
                for (long num3 = 0L; num3 < num8; num3 += 2)
                {
                    float num14;
                    for (long num = num3; num < 2 * fftFrameSize; num += num7)
                    {
                        num14 = fftBuffer[num + num8] * num9 - fftBuffer[num + num8 + 1] * num10;
                        float num15 = fftBuffer[num + num8] * num10 + fftBuffer[num + num8 + 1] * num9;
                        fftBuffer[num + num8] = fftBuffer[num] - num14;
                        fftBuffer[num + num8 + 1] = fftBuffer[num + 1] - num15;
                        fftBuffer[num] += num14;
                        fftBuffer[num + 1] += num15;
                    }
                    num14 = num9 * num12 - num10 * num13;
                    num10 = num9 * num13 + num10 * num12;
                    num9 = num14;
                }
            }
        }

        /*public static void ShortTimeFourierTransform(
            Span<float> fftBuffer,
            long fftFrameSize,
            long sign)
        {
            for (int num = 2; num < 2 * fftFrameSize - 2; num += 2)
            {
                int num2 = 2; int num3 = 0;
                while (num2 < 2 * fftFrameSize)
                {
                    if ((num & num2) != 0L) num3++;
                    num3 <<= 1; num2 <<= 1;
                }
                if (num < num3)
                {
                    float num4 = fftBuffer[num];
                    fftBuffer[num] = fftBuffer[num3];
                    fftBuffer[num3] = num4;
                    num4 = fftBuffer[num + 1];
                    fftBuffer[num + 1] = fftBuffer[num3 + 1];
                    fftBuffer[num3 + 1] = num4;
                }
            }
            int num5 = (int)(Math.Log(fftFrameSize) / Math.Log(2.0) + 0.5);
            int num6 = 0; int num7 = 2;
            for (; num6 < num5; num6++)
            {
                num7 <<= 1;
                int num8 = num7 >> 1;
                float num9 = 1f; float num10 = 0f;
                float num11 = MathF.PI / (float)(num8 >> 1);
                float num12 = (float)Math.Cos(num11);
                float num13 = (float)((double)sign * Math.Sin(num11));
                for (int num3 = 0; num3 < num8; num3 += 2)
                {
                    float num14;
                    for (int num = num3; num < 2 * fftFrameSize; num += num7)
                    {
                        num14 = fftBuffer[num + num8] * num9 - fftBuffer[num + num8 + 1] * num10;
                        float num15 = fftBuffer[num + num8] * num10 + fftBuffer[num + num8 + 1] * num9;
                        fftBuffer[num + num8] = fftBuffer[num] - num14;
                        fftBuffer[num + num8 + 1] = fftBuffer[num + 1] - num15;
                        fftBuffer[num] += num14;
                        fftBuffer[num + 1] += num15;
                    }
                    num14 = num9 * num12 - num10 * num13;
                    num10 = num9 * num13 + num10 * num12;
                    num9 = num14;
                }
            }
        }*/

        /*public void ResetBuffers()
        {
            gRover = 0;
            _smoothPitch = 1.0f;
            Array.Clear(gInFIFO, 0, gInFIFO.Length);
            Array.Clear(gOutFIFO, 0, gOutFIFO.Length);
            Array.Clear(gFFTworksp, 0, gFFTworksp.Length);
            Array.Clear(gLastPhase, 0, gLastPhase.Length);
            Array.Clear(gSumPhase, 0, gSumPhase.Length);
            Array.Clear(gOutputAccum, 0, gOutputAccum.Length);
            Array.Clear(gAnaFreq, 0, gAnaFreq.Length);
            Array.Clear(gAnaMagn, 0, gAnaMagn.Length);
            Array.Clear(gSynFreq, 0, gSynFreq.Length);
            Array.Clear(gSynMagn, 0, gSynMagn.Length);
        }*/
    }

}

