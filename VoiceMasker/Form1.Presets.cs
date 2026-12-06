using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoiceMasker.SpecialEffects;

namespace VoiceMasker
{
    class C { }
    public partial class Form1
    {
        /// <summary>
        /// Prepares preset list
        /// </summary>
        private void PreparePresets()
        {
            PresetMenu.Items.Clear();
            var presets = from pres in Directory.GetFiles(PresetFolderPath)
                          where pres.EndsWith(".txt")
                          select pres;

            foreach (string file in presets)
            {
                try
                {
                    VoicePreset preset = VoicePreset.FromFile(file);
                    ToolStripItem item = PresetMenu.Items.Add(preset.Name);
                    item.Tag = preset;
                    item.Click += OnPresetClicked;
                }
                catch (Exception e)
                {
                    MessageBox.Show(
                        $"Nastąpił błąd {e.Message} podczas odczytu pliku: {file}",
                        "Voice Masking Application",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

            ToolStripItem last = PresetMenu.Items.Add("Własny");
            last.Click += (s, e) => {
                EnableVoiceMenu();
                voiceMasker.SetPitch(CurrentPitch);
                voiceMasker.SetTimbre((float)CurrentTimbre);
                voiceMasker.effectEngine.SetReverb_Mix((float)CurrentReverbMix);
                voiceMasker.effectEngine.SetReverb_Decay((float)CurrentReverbDecay);
                voiceMasker.effectEngine.SetReverb_Damping((float)CurrentReverbDamping);
                voiceMasker.effectEngine.SetRingFrequency((float)CurrentRingFrequency);
                voiceMasker.effectEngine.SetBits((int)CurrentBits);
                voiceMasker.effectEngine.SetEcho_Feedback((float)CurrentEcho);
                voiceMasker.effectEngine.CurrentVoice = Voice.FromString(Voices.Text.Split(':')[1].Trim());
                PresetDropDown.Text = "Preset: Własny";
                SavePreset.Enabled = true;
            };
        }

        /// <summary>
        /// Raised when preset is clicked
        /// </summary>
        /// <param name="sender">Sender</param>
        /// <param name="e">Additional arguments</param>
        private void OnPresetClicked(object? sender, EventArgs e)
        {
            ToolStripItem item = (ToolStripItem)sender;
            DisableVoiceMenu();
            VoicePreset preset = (VoicePreset)item.Tag;
            ApplyPreset(preset);
        }

        /// <summary>
        /// Applies preset
        /// </summary>
        /// <param name="preset">Reference to preset</param>
        private void ApplyPreset(VoicePreset preset)
        {
            voiceMasker.ApplyPreset(preset);
            PresetDropDown.Text = "Preset: " + preset.Name;
            //VoiceMenu.Text = "Głos: " + preset.Preset_Voice;
            SavePreset.Enabled = false;
        }
    }
}
