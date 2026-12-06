using NAudio;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.Diagnostics;
using System.Windows.Forms;
using VoiceMasker;
using VoiceMasker.SpecialEffects;
namespace VoiceMaskerTest
{
    [TestClass]
    /*
     Effect engine tests
     */
    public sealed class EffectEngineTests
    {
        readonly VoiceMasker.VoiceMasker masker = new();
        [TestMethod]
        public void ReverbMix_SetTest()
        {
            masker.effectEngine.SetReverb_Mix(1.0f);
            Assert.AreEqual(1.0f, masker.effectEngine.reverb.Mix);
        }

        [TestMethod]
        public void ReverbDecay_SetTest()
        {
            masker.effectEngine.SetReverb_Decay(0.5f);
            Assert.AreEqual(0.5f, masker.effectEngine.reverb.Decay);
        }

        [TestMethod]
        public void ReverbDamping_SetTest()
        {
            masker.effectEngine.SetReverb_Damping(0.75f);
            Assert.AreEqual(0.75f, masker.effectEngine.reverb.Damping);
        }

        [TestMethod]
        public void RingFrequency_SetTest()
        {
            masker.effectEngine.SetRingFrequency(50.0f);
            Assert.AreEqual(50.0f, masker.effectEngine.ringModulator.TargetCarrierFreq);
        }

        [TestMethod]
        public void Bits_SetTest()
        {
            masker.effectEngine.SetBits(10);
            Assert.AreEqual(10, masker.effectEngine.bitCrusher.TargetBits);
        }

        [TestMethod]
        public void Echo_SetTest()
        {
            masker.effectEngine.SetEcho_Feedback(0.3f);
            Assert.AreEqual(0.3f, masker.effectEngine.echo.FeedBack);
        }

        [TestMethod]
        // This tests if preset is applied correctly
        public void ApplyPresetTest()
        {
            VoicePreset preset = new (
                name: "Testowy preset",
                Pitch: 0.75m,
                reverb_mix: 0.2m,
                reverb_decay: 0.7m,
                ring_freq: 0m,
                bit_Crush: 10m,
                timbre: 1.0m,
                echo: 0.7m
            );

            preset.Preset_Voice = new Alien();

            masker.ApplyPreset(preset);

            Assert.AreEqual("Testowy preset", preset.Name);

            Assert.AreEqual((float)preset.Pitch, masker.Pitch);

            Assert.AreEqual((float)preset.Reverb_Mix,
                masker.effectEngine.reverb.Mix);

            Assert.AreEqual((float)preset.Reverb_Decay,
                masker.effectEngine.reverb.Decay);

            Assert.AreEqual((float)preset.Reverb_Damping,
                masker.effectEngine.reverb.Damping);

            Assert.AreEqual((float)preset.Ring_Frequency,
                masker.effectEngine.ringModulator.TargetCarrierFreq);

            Assert.AreEqual((int)preset.Bit_Crush,
                masker.effectEngine.bitCrusher.TargetBits);

            Assert.AreEqual((float)preset.Echo,
                masker.effectEngine.echo.FeedBack);

            Assert.AreEqual((float)preset.Timbre,
                masker.pitchShifter.timbreShift);

            Assert.AreEqual(preset.Preset_Voice, masker.effectEngine.CurrentVoice);
        }

        [TestMethod]
        /*
            This test checks if presets are saving and loading correctly
         */
        public void SavePresetTest()
        {
            VoicePreset preset = new(
                name: "Testowy preset",
                Pitch: 0.75m,
                reverb_mix: 0.2m,
                reverb_decay: 0.7m,
                ring_freq: 0m,
                bit_Crush: 10m,
                timbre: 1.0m,
                echo: 0.7m
            );

            string path = preset.ToFile();
            VoicePreset voicePreset = VoicePreset.FromFile(path);

            Assert.AreEqual(preset, voicePreset);
            masker.Dispose();
        }

    }

    [TestClass]
    /*
     *  This class tests if I/0 devices are working correctly
     */
    public sealed class IODevicesTest
    {
        readonly VoiceMasker.VoiceMasker masker = new();
        [TestMethod]
        // Tests if cable id is correct
        public void CableTest()
        {
            var devices = Form1.GetOutputDevices();
            MMDevice? cable = null;
            foreach (var device in devices) 
            {
                if(device.FriendlyName
                    == "CABLE In 16ch (VB-Audio Virtual Cable)")
                {
                    cable = device;
                    break;
                }
            }
            Assert.AreEqual(masker.Virtual_Cable.FriendlyName, cable.FriendlyName);
        }

        [TestMethod]
        // Tests if input device is set correctly
        public void InputDeviceChange_Test()
        {
            var devices = Form1.GetInputDevices();
            foreach(var device in devices)
            {
                masker.SetInputDevice(device);
                Assert.AreEqual(masker.InputDevice.FriendlyName,
                    device.FriendlyName);
            }
        }

        [TestMethod]
        // Tests if speaker used at microphone test is correct
        public void OutputDeviceChange_Test()
        {
            var devices = Form1.GetOutputDevices();
            foreach (var device in devices)
            {
                masker.SetMicTestDevice(device);
                Assert.AreEqual(masker.OutputDevice.FriendlyName,
                    device.FriendlyName);
            }
        }

    }

    [TestClass]
    public sealed class FormTests
    {
        static Form1? form;

        [ClassInitialize]
        public static void Setup(TestContext context)
        {
            form = new Form1();
        }

        [TestMethod]
        public void SetInputDeviceTest()
        {
            MMDevice device = Form1.GetDefaultInputDevice();
            form.SetInputDeviceName(device);
            Assert.AreEqual(
                "Wejście: " + device.FriendlyName,
                form.DropDownInput.Text
            );
        }

        [TestMethod]
        public void SetOutputDeviceTest()
        {
            MMDevice device = Form1.GetDefaultOutputDevice();
            form.SetOutputDeviceName(device);
            Assert.AreEqual(
                "Wyjście: " + device.FriendlyName,
                form.DropDownOutput.Text
            );
        }

        [TestMethod]
        public void PitchSliderTest()
        {
            // This should raise ValueChanged event
            form.PitchSlider.Value = 0.6m;

            // Checks if new value is applied
            Assert.AreEqual((float)form.PitchSlider.Value, form.voiceMasker.Pitch);

            // Another value
            form.PitchSlider.Value = 1.6m;
            Assert.AreEqual((float)form.PitchSlider.Value, form.voiceMasker.Pitch);
        }

        [TestMethod]
        public void TimbreSliderTest()
        {
            form.TimbreSlider.Value = 0.6m;

            Assert.AreEqual(
                (float)form.TimbreSlider.Value,
                form.voiceMasker.pitchShifter.timbreShift
            );


            // Another value
            form.TimbreSlider.Value = -0.6m;
            Assert.AreEqual(
                (float)form.TimbreSlider.Value,
                form.voiceMasker.pitchShifter.timbreShift
            );
        }

        [TestMethod]
        public void ReverbSlidersTest()
        {
            form.ReverbMixSlider.Value = 0.6m;
            Assert.AreEqual((float)form.ReverbMixSlider.Value,
                form.voiceMasker.effectEngine.reverb.Mix);

            form.ReverbDecaySlider.Value = 0.6m;
            Assert.AreEqual((float)form.ReverbDecaySlider.Value,
                form.voiceMasker.effectEngine.reverb.Decay);

            form.ReverbDampingSlider.Value = 0.6m;
            Assert.AreEqual((float)form.ReverbDampingSlider.Value,
                form.voiceMasker.effectEngine.reverb.Damping);

            form.ReverbMixSlider.Value = 0.2m;
            Assert.AreEqual((float)form.ReverbMixSlider.Value,
                form.voiceMasker.effectEngine.reverb.Mix);

            form.ReverbDecaySlider.Value = 0.3m;
            Assert.AreEqual((float)form.ReverbDecaySlider.Value,
                form.voiceMasker.effectEngine.reverb.Decay);

            form.ReverbDampingSlider.Value = 0.4m;
            Assert.AreEqual((float)form.ReverbDampingSlider.Value,
                form.voiceMasker.effectEngine.reverb.Damping);
        }

        [TestMethod]
        public void EchoSliderTest()
        {
            form.EchoFeedBackSlider.Value = 0.5m;

            Assert.AreEqual((float)form.EchoFeedBackSlider.Value,
                form.voiceMasker.effectEngine.echo.FeedBack);

            form.EchoFeedBackSlider.Value = 0.0m;

            Assert.AreEqual((float)form.EchoFeedBackSlider.Value,
                form.voiceMasker.effectEngine.echo.FeedBack);
        }

        [TestMethod]
        public void RingModulatorSliderTest()
        {
            form.RingModulationSlider.Value = 0.7m;

            Assert.AreEqual((float)form.RingModulationSlider.Value,
                form.voiceMasker.effectEngine.ringModulator.TargetCarrierFreq);

            form.RingModulationSlider.Value = 0.0m;

            Assert.AreEqual((float)form.RingModulationSlider.Value,
                form.voiceMasker.effectEngine.ringModulator.TargetCarrierFreq);
        }

        [TestMethod]
        public void BitCrushSliderTest()
        {
            form.BitCrusherSlider.Value = 5m;
            Assert.AreEqual((int)form.BitCrusherSlider.Value,
                form.voiceMasker.effectEngine.bitCrusher.TargetBits);

            form.BitCrusherSlider.Value = 7m;
            Assert.AreEqual((int)form.BitCrusherSlider.Value,
                form.voiceMasker.effectEngine.bitCrusher.TargetBits);
        }

        [ClassCleanup]
        public static void Cleanup()
        {
            form?.Dispose();
        }
    }
}
