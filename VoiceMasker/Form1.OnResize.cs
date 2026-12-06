using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    class B { }
    public partial class Form1
    {
        private void OnResize(object? sender, EventArgs e)
        {
            ResizeVoiceSettings();
            ResizePitchSlider();

            // Centering some labels
            ReverbText.Left = this.Width / 2 - ReverbText.Width / 2;
            VoiceText.Left = this.Width / 2 - VoiceText.Width / 2;
            RingModulationText.Left = this.Width / 2 - RingModulationText.Width / 2;
            BitCrusherText.Left = this.Width / 2 - BitCrusherText.Width / 2;

            int sliderwidth = RecalculateSliderWidth();

            ReverbMixSlider.Width = sliderwidth;
            ReverbDecaySlider.Width = sliderwidth;
            ReverbDampingSlider.Width = sliderwidth;
            RingModulationSlider.Width = sliderwidth;
            BitCrusherSlider.Width = sliderwidth;
            TimbreSlider.Width = sliderwidth;
            EchoFeedBackSlider.Width = sliderwidth;
        }

        /// <summary>
        /// Calculates new slider width.
        /// </summary>
        /// <returns>New slider width</returns>
        private int RecalculateSliderWidth()
        {
            return this.Width - 50;
        }

        /// <summary>
        /// Resizes pitch slider
        /// </summary>
        private void ResizePitchSlider()
        {
            PitchSlider.Width = this.Width - 50;
        }

        /// <summary>
        /// Calculates pitch scale divisions
        /// </summary>
        /// <returns>Scale divisions</returns>
        private int CalculatePitchScaleDivisions()
        {
            return (int)(((Pitch_MAX - Pitch_MIN) / Pitch_SmallChange) / 5);
        }

        private int CalculateScaleDivisions(
            decimal max, decimal min, decimal smallChange, int steps)
        {
            return (int)(((max - min) / smallChange) / steps);
        }

        /// <summary>
        /// Resizes voice settings
        /// </summary>
        private void ResizeVoiceSettings()
        {
            VoiceSettings.Height = this.Height - VoiceSettings.Top;
            VoiceSettings.Width = this.Width - 15;
        }

        /// <summary>
        /// Performs auto placement of controls in VoiceSettings
        /// </summary>
        /// <returns>Stack height</returns>
        public int CreateVoiceSettings()
        {
            int stackheight = 10;
            foreach (Control c in VoiceSettings.Controls)
            {
                c.Top = stackheight;
                stackheight += c is Label? c.Height + 2 : c.Height + 10;
            }
            return stackheight;
        }
    }
}
