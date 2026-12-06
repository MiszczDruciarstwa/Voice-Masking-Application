using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    public class S { }
    public partial class Form1
    {
        /// <summary>
        /// When raised invokes preset save dialog and saves preset
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnSavePreset(object? sender, EventArgs e)
        {
            PresetDialog presetDialog = new PresetDialog();
            DialogResult result = presetDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                VoicePreset preset = new VoicePreset(
                name: presetDialog.ResultText,
                Pitch: (decimal)CurrentPitch,
                reverb_mix: CurrentReverbMix,
                reverb_decay: CurrentReverbDecay,
                reverb_damping: CurrentReverbDamping,
                bit_Crush: CurrentBits,
                timbre: CurrentTimbre,
                echo: CurrentEcho
                );
                preset.Preset_Voice = voiceMasker.effectEngine.CurrentVoice;
                preset.ToFile();

                PreparePresets();
                this.ApplyPreset(preset);
                DisableVoiceMenu();
            }
        }
    }
}
