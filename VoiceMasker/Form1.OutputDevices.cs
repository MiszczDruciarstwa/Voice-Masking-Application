using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    public class A { }
    public partial class Form1
    {
        /// <summary>
        /// Searches for active output devices
        /// </summary>
        /// <exception cref="NullReferenceException"></exception>
        private void PrepareOutputDevices()
        {
            if (OutputDevices == null)
            {
                throw new NullReferenceException(
                    "Output devices menu is null!");
            }
            OutputDevices.Items.Clear();
            var devices = GetOutputDevices();

            foreach (var device in devices)
            {
                // Prevents from accidental connection
                if(device.FriendlyName ==
                    "CABLE In 16ch (VB-Audio Virtual Cable)"
                    ||
                    device.FriendlyName ==
                    "CABLE Input (VB-Audio Virtual Cable)"
                )
                {
                    continue;
                }

                ToolStripItem item = OutputDevices.Items.Add(
                    device.FriendlyName);
                item.Tag = device;
                item.Click += (s, e) =>
                {
                    if (!CheckDeviceState(device))
                    {
                        return;
                    }
                    voiceMasker.SetMicTestDevice(device);
                    SetOutputDeviceName(device);
                    SaveOutputDevice(device);
                };

            }
        }

        public void SetOutputDeviceName(MMDevice deviceID)
        {
            string name = "Wyjście: " + deviceID.FriendlyName;
            DropDownOutput.Text = name;
        }

    }
}
