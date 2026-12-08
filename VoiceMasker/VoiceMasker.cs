using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;
using RNNoise.NET;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using VoiceMasker.SpecialEffects;

namespace VoiceMasker
{
    public sealed class VoiceMasker
    {
        WasapiCapture waveIn;
        WasapiOut waveOut;
        ZeroLatencyProvider waveProvider;

        /// <summary>
        /// Current input device
        /// </summary>
        public MMDevice? InputDevice { get; private set; }

        /// <summary>
        /// Current output device
        /// </summary>
        public MMDevice? OutputDevice { get; private set; }

        /// <summary>
        /// Reference to virtual cable
        /// </summary>
        public MMDevice? Virtual_Cable { get; private set; }

        readonly WaveFormat InputFormat = WaveFormat.CreateIeeeFloatWaveFormat(48000, 1);

        private const int FFTFrameSize = 1024;

        public readonly SmbPitchShifter pitchShifter = new(FFTFrameSize);
        public readonly EffectEngine effectEngine = new();
        private readonly Denoiser denoiser = new();

        private float PitchShiftFactor = 0.78f;

        /// <summary>
        /// If true voice will be denoised, otherwise denoising will be skipped
        /// </summary> 
        public bool AiDenoise = true;

        /// <summary>
        /// Indicates if masker is masking
        /// </summary>
        public bool isMasking { get ; private set; }

        /// <summary>
        /// Indicates if voice masker is in microphone test mode
        /// </summary>
        public bool Microphone_Test = false;

        public float Pitch
        {
            get
            {
                return PitchShiftFactor;
            }
        }

        /// <summary>
        /// Indicates if masker is initialized
        /// </summary>
        private bool Init = false;

        public VoiceMasker()
        {
            isMasking = false;
            var inputDevices = Form1.GetInputDevices();
            var outputDevices = Form1.GetOutputDevices();

            int i = 0;
   
            // Searching for virtual cable
            foreach (var device in outputDevices)
            {
                if (device.FriendlyName
                    == "CABLE In 16ch (VB-Audio Virtual Cable)")
                {
                    Virtual_Cable = device;
                    break;
                }
                i++;
            }

            InputDevice = inputDevices[0];
            OutputDevice = outputDevices[0];

            waveIn = new WasapiCapture(InputDevice, true, 10)
            {
                ShareMode = AudioClientShareMode.Shared,
                WaveFormat = InputFormat,
                
            };
            waveIn.DataAvailable += OnAudioDataAvailable;

            waveProvider = new(waveIn.WaveFormat);
            if(Virtual_Cable == null)
            {
                waveOut = new WasapiOut(OutputDevice,
                AudioClientShareMode.Shared, true, 2)
                {

                };
                return;
            }
            waveOut = new WasapiOut(Virtual_Cable,
                AudioClientShareMode.Exclusive, true, 2)
            {

            };
            //waveOut.Init(waveProvider);
        }


        private void OnAudioDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (e.BytesRecorded == 0) return;

            Span<byte> validBytes = e.Buffer.AsSpan(0, e.BytesRecorded);
            Span<float> audioSpan = MemoryMarshal.Cast<byte, float>(validBytes);

            if (AiDenoise)
            {
                // RNNoise 
                denoiser.Denoise(audioSpan, finish: false);
            }
            
            float targetEffectiveFormant = 0.58f;

            float formantShift = Math.Clamp(targetEffectiveFormant / PitchShiftFactor, 0.35f, 0.95f /*1.35*/);

            pitchShifter.PitchShift(
                pitchShift: PitchShiftFactor,
                numSampsToProcess: audioSpan.Length,
                formantShift: formantShift,
                osamp: 8,
                sampleRate: InputFormat.SampleRate,
                data: audioSpan
            );

            effectEngine.Process(audioSpan);

            waveProvider.WriteAndProcess(e.Buffer, e.BytesRecorded);
        }

        [Obsolete("This method is deprecated, " +
            "use SetMicTestDevice instead")]
        /// <summary>
        /// Sets output device used during microphone test
        /// </summary>
        /// <param name="device">Device</param>
        public void SetMicrophoneTestOutputDevice(MMDevice device)
        {
            OutputDevice = device;
            if (Microphone_Test)
            {
                ChangeOutputDevice(OutputDevice);
            }
        }

        
        /// <summary>
        /// Sets output device used during microphone test
        /// </summary>
        /// <param name="device">Device</param>
        public void SetMicTestDevice(MMDevice device)
        {
            OutputDevice = device;
            if (Microphone_Test)
            {
                ChangeOutputDevice(OutputDevice);
            }
        }

        /// <summary>
        /// Changes output device without waiting for stop
        /// </summary>
        /// <param name="device">Device</param>
        private void ChangeOutputDevice(MMDevice device)
        {
            if (!isMasking)
            {
                return;
            }
            waveOut.Stop();
            waveOut.Dispose();
            waveOut = new WasapiOut(device, AudioClientShareMode.Shared, true, 10)
            {

            };

            waveOut.Init(waveProvider);
            Debug.WriteLine($"Tymczasowa zmiana wyjścia na:  {device}");
            waveOut.Play();
        }

        /// <summary>
        /// Changes output to virtual cable
        /// </summary>
        private void ChangeOutputToCable()
        {
            if(Virtual_Cable == null)
            {
                waveOut.Stop();
                return;
            }
            if (isMasking)
            {
                waveOut.Dispose();
            }
            try {
                waveOut = new WasapiOut(Virtual_Cable,
                    AudioClientShareMode.Exclusive, true, 5)
                {

                };
            } 
            catch(Exception)
            {
                waveOut = new WasapiOut(Virtual_Cable,
                    AudioClientShareMode.Shared, true, 5)
                {

                };
            }

            waveOut.Init(waveProvider);
            if (isMasking)
            {
                waveOut.Play();
            }
        }

        public void SetInputDevice(MMDevice targetDevice)
        {
            InputDevice = targetDevice;
            
            waveIn.Dispose();

            waveIn = new WasapiCapture(InputDevice, true, 10)
            {
                ShareMode = AudioClientShareMode.Shared,
                WaveFormat = InputFormat
            };
            waveIn.DataAvailable += OnAudioDataAvailable;

            Debug.WriteLine($"Zmiana wejścia na:  {targetDevice}");
            if (isMasking)
            {
                waveIn.StartRecording();
            }
        }

        /// <summary>
        /// Starts microphone test
        /// </summary>
        public void StartMicrophoneTest()
        {
            if(OutputDevice == null)
            {
                return;
            }
            if(waveIn.CaptureState == CaptureState.Stopped)
            {
                waveIn.StartRecording();
            }

            if (!isMasking)
            {
                isMasking = true;
            }
            ChangeOutputDevice(OutputDevice);
            Microphone_Test = true;
        }

        /// <summary>
        /// Ends microphone test
        /// </summary>
        public void EndMicrophoneTest()
        {
            ChangeOutputToCable();
            Microphone_Test = false;
        }

        /// <summary>
        /// Starts masking
        /// </summary>
        public void Start()
        {
            if (!Init)
            {
                waveOut.Init(waveProvider);
            }
            waveIn.StartRecording();
            if (Virtual_Cable == null && !Microphone_Test)
            {
                return;
            }
            
            waveOut.Play();
            isMasking = true;
        }

        public void Stop()
        {
            waveIn.StopRecording();
            waveOut.Stop();
            isMasking = false;
        }

        /// <summary>
        /// Sets pitch factor
        /// </summary>
        /// <param name="newPitch">New pitch value (0.5 - 2.0)</param>
        public void SetPitch(float newPitch)
        {
            PitchShiftFactor = newPitch;
        }

        /// <summary>
        /// Sets timbre
        /// </summary>
        /// <param name="timbre">timbre value</param>
        public void SetTimbre(float timbre)
        {
            pitchShifter.timbreShift = timbre;
        }

        /// <summary> 
        /// Stops masking
        /// </summary>
        public void StopMasking()
        {
            if (waveIn != null)
            {
                waveIn.DataAvailable -= OnAudioDataAvailable;
                waveIn.StopRecording();
                waveIn.Dispose();
            }
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
            }
        }

        /// <summary>
        /// Applies preset
        /// </summary>
        /// <param name="preset">Reference to preset</param>
        public void ApplyPreset(VoicePreset preset)
        {
            SetPitch((float)preset.Pitch);
            pitchShifter.timbreShift = (float)preset.Timbre;
            effectEngine.ApplyPreset(preset);
        }

        /// <summary>
        /// Sets current voice
        /// </summary>
        /// <param name="voice">Voice to set</param>
        public void SetVoice(Voice voice)
        {
            effectEngine.CurrentVoice = voice;
        }

        public void Dispose()
        {
            Stop();
            waveIn?.Dispose();
            waveOut?.Dispose();
        }
    }
}
