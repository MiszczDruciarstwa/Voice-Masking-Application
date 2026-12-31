using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    public class D { }
    public partial class Form1
    {
        /// <summary>
        /// Settings folder path
        /// </summary>
        public static readonly string SettingsFolderPath = "Settings";

        /// <summary>
        /// Input device setting path
        /// </summary>
        public readonly string Settings_InputDevicePath = Path.Combine(
            SettingsFolderPath, "inputdevice.txt");

        /// <summary>
        /// Output device setting path
        /// </summary>
        public readonly string Settings_OutputDevicePath = Path.Combine(
            SettingsFolderPath, "outputdevice.txt");

        /// <summary>
        /// Saves input device name
        /// </summary>
        /// <param name="deviceID">Device</param>
        private void SaveInputDevice(MMDevice deviceID)
        {
            File.WriteAllText(Settings_InputDevicePath, deviceID.FriendlyName);
        }

        /// <summary>
        /// Sets input device during application initalization. When doesn't find 
        /// specified device it will use default device.
        /// </summary>
        private void LoadInputDevice()
        {
            if (!File.Exists(Settings_InputDevicePath)) 
            {
                SetDefaultInput();
                return;
            }
            string deviceName = File.ReadAllText(Settings_InputDevicePath);
            //int device = 0;
            foreach (ToolStripItem item in InputDevices.Items)
            {
                MMDevice device = (MMDevice)item.Tag;
                if(device == null)
                {
                    continue;
                }
                if (device.FriendlyName == deviceName) 
                {
                    voiceMasker.SetInputDevice(device);
                    SetInputDeviceName(device);
                    return;
                }
            }
            SetDefaultInput();
        }

        /// <summary>
        /// Sets default input device as current
        /// </summary>
        private void SetDefaultInput()
        {
            MMDevice device = GetDefaultInputDevice();
            voiceMasker.SetInputDevice(device);
            SetInputDeviceName(device);
        }

        /// <summary>
        /// Saves output device name
        /// </summary>
        /// <param name="deviceID">Output device</param>
        private void SaveOutputDevice(MMDevice deviceID)
        {
            File.WriteAllText(Settings_OutputDevicePath, deviceID.FriendlyName);
        }
        /// <summary>
        /// Sets output device during application initialization.
        /// </summary>
        private void LoadOutputDevice() 
        {
            if (!File.Exists(Settings_OutputDevicePath))
            {
                SetDefaultOutput();
                return;
            }
            string deviceName = File.ReadAllText(Settings_OutputDevicePath);

            foreach (ToolStripItem item in OutputDevices.Items)
            {
                MMDevice device = (MMDevice)item.Tag;
                if (device == null)
                {
                    continue;
                }
                if (device.FriendlyName == deviceName)
                {
                    voiceMasker.SetMicTestDevice(device);
                    SetOutputDeviceName(device);
                    return;
                }
            }
            SetDefaultOutput();
        }

        /// <summary>
        /// Sets default output device as used
        /// </summary>
        private void SetDefaultOutput()
        {
            MMDevice device = GetDefaultOutputDevice();
            voiceMasker.SetMicTestDevice(device);
            SetOutputDeviceName(device);
        }
    }
}
