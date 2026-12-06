using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    public class E { }
    public partial class Form1
    {
        /// <summary>
        /// Searches for active audio input devices
        /// </summary>
        /// <exception cref="NullReferenceException">When input devices list is null</exception>
        private void PrepareInputDevices()
        {
            if (InputDevices == null)
            {
                throw new NullReferenceException(
                    "Input devices menu is null!");
            }
            InputDevices.Items.Clear();
            var devices = GetInputDevices();

            foreach(var device in devices)
            {
                // Prevents from accidental connection
                if (device.FriendlyName ==
                    "CABLE Output (VB-Audio Virtual Cable)")
                { continue; }

                ToolStripItem item = InputDevices.Items.Add(
                    device.FriendlyName);
                item.Tag = device;
                item.Click += (s, e) => 
                {
                    if (!CheckDeviceState(device))
                    {
                        return;
                    }
                    voiceMasker.SetInputDevice(device);
                    SetInputDeviceName(device);
                    SaveInputDevice(device);
                };
            }
        }

        /// <summary>
        /// Checks 
        /// </summary>
        /// <param name="device"></param>
        /// <returns></returns>
        private bool CheckDeviceState(MMDevice device)
        {
            if (device.State == DeviceState.NotPresent)
            {
                MessageBox.Show(
                    "Wybrane urządzenie nie jest widoczne!",
                    "Błąd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return false;
            }
            else if(device.State == DeviceState.Disabled)
            {
                MessageBox.Show(
                    "Wybrane urządzenie zostało wyłączone!",
                    "Błąd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return false;
            }
            else if (device.State == DeviceState.Unplugged)
            {
                MessageBox.Show(
                    "Wybrane urządzenie jest odłączone!",
                    "Błąd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return false;
            }
            return true;
        }

        /// <summary>
        /// Sets input device name in form 
        /// </summary>
        /// <param name="deviceID"></param>
        public void SetInputDeviceName(MMDevice deviceID)
        {
            string name = "Wejście: " + deviceID.FriendlyName;
            //string name = CreateDeviceText("Wejście: ", deviceID);
            DropDownInput.Text = name;
        }

        /// <summary>
        /// Shows input devices menu
        /// </summary>
        /// <param name="sender">Sender</param>
        /// <param name="e">Additional args</param>
        private void OnInputButtonClick(object? sender, EventArgs e)
        {
            Button btn = (Button)sender;
            InputDevices.Show(btn, new Point(0, btn.Height));
        }

        /*private string CreateDeviceText(string start, MMDevice device)
        {
            string result = start + device.FriendlyName;
            using Graphics g = this.CreateGraphics();
            int textlength = (int)g.MeasureString(result, ButtonFont).Width;
            if(textlength > DeviceButtonWidth)
            {
                int charwidth = (int)g.MeasureString("A", ButtonFont).Width;
                int maxchars = textlength / charwidth;
                string output = result[..maxchars] + "...";
                return output;
            }
            return result;
        }*/
    }
}
