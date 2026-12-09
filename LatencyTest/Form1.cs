using NAudio;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.Diagnostics;
using System.Runtime.InteropServices;
namespace LatencyTest
{
    public partial class Form1 : Form
    {
        private bool Testing = false;
        MMDeviceCollection InputDevices;
        public Form1()
        {
            InitializeComponent();
            InputDevices = new MMDeviceEnumerator().EnumerateAudioEndPoints(
                DataFlow.Capture, DeviceState.Active);
            int device1 = 2;
            int device2 = 1;

            waveIn = new WasapiCapture(InputDevices[device1], true, 10) {
                
            };

            waveOut = new WasapiCapture(InputDevices[device2],
                 true, 10);

            Debug.WriteLine("1:" +InputDevices[device1]);
            Debug.WriteLine("2:"+InputDevices[device2]);

            waveIn.DataAvailable += WaveIn_DataAvailable;
            waveOut.DataAvailable += WaveOut_DataAvailable;

            var OutputDevices = new MMDeviceEnumerator().EnumerateAudioEndPoints(
                DataFlow.Render, DeviceState.Active);
        }

        private long startTicks = 0;
        private long lastNoiseTicks = 0;
        private volatile bool isMeasuring = false;
        WasapiCapture waveIn;
        WasapiCapture waveOut;
        private int MaxLatency = 0;
        private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
        {
            long now = Stopwatch.GetTimestamp();
            Span<float> audioSpan = MemoryMarshal.Cast<byte, float>(e.Buffer.AsSpan(0, e.BytesRecorded));
            float maxAmp = 0;
            foreach (float sample in audioSpan)
            {
                float abs = Math.Abs(sample);
                if (abs > maxAmp) maxAmp = abs;
            }

            // Reset measuring when latency is bigger than 500ms
            if (isMeasuring && (now - startTicks) > (Stopwatch.Frequency / 2))
            {
                isMeasuring = false;
            }

            if (maxAmp > 0.015f)
            {
                // Starts measuring after 500ms of silence
                if (!isMeasuring && (now - lastNoiseTicks) > (Stopwatch.Frequency / 4))
                {
                    startTicks = now;
                    isMeasuring = true;
                }
                lastNoiseTicks = now;
            }

        }
        private void WaveOut_DataAvailable(object? sender, WaveInEventArgs e)
        {
            if (!isMeasuring) return;
            Span<float> audioSpan = MemoryMarshal.Cast<byte, float>(e.Buffer.AsSpan(0, e.BytesRecorded));
            foreach (float sample in audioSpan)
            {
                if (Math.Abs(sample) > 0.008f)
                {
                    double latencyMs = ((Stopwatch.GetTimestamp() - startTicks) * 1000.0) / Stopwatch.Frequency;
                    Debug.WriteLine($"Latencja: {latencyMs:F1} ms");
                    MaxLatency = (int)Math.Max(MaxLatency, latencyMs);
                    isMeasuring = false;
                    break;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Testing = !Testing;
            if (Testing)
            {
                testbutton.Text = "Zakoñcz test";
                waveIn.StartRecording();
                waveOut.StartRecording();
                MaxLatency = 0;
            }
            else
            {
                testbutton.Text = "Rozpocznij test";
                waveIn.StopRecording();
                waveOut.StopRecording();
            }
        }
    }
}
