using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoiceMasker.SpecialEffects;
namespace VoiceMasker
{
    public class VoicePreset
    {
        public decimal Pitch { get; set; }
        public string Name { get; set; }
        public decimal Reverb_Mix { get; set; }
        public decimal Reverb_Decay { get; set; }
        public decimal Reverb_Damping {get; set;}
        public decimal Ring_Frequency { get; set;}
        public decimal Bit_Crush { get; set;}
        public decimal Timbre { get; set; }
        public Voice Preset_Voice { get; set; }
        public decimal Echo { get; set; }
        public VoicePreset(
            string name,
            decimal Pitch,
            decimal reverb_mix = 0m,
            decimal reverb_decay = 0m,
            decimal reverb_damping = 0m,
            decimal ring_freq = 0m,
            decimal bit_Crush = 0m,
            decimal timbre = 0m,
            decimal echo = 0m
            
        )
        {
            this.Name = name;
            this.Pitch = Pitch;

            this.Reverb_Mix = reverb_mix;
            this.Reverb_Decay = reverb_decay;
            this.Reverb_Damping = reverb_damping;
            this.Ring_Frequency = ring_freq;
            this.Bit_Crush = bit_Crush;
            this.Timbre = timbre;
            this.Echo = echo;
            Preset_Voice = new DefaultVoice();
        }

        /// <summary>
        /// Creates preset file
        /// </summary>
        public string ToFile()
        {
            if (Name == "") return "";
            string folder = Form1.PresetFolderPath;

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string text =
                $"Pitch={Pitch}\n" +
                $"Name={Name}\n" +
                $"Reverb_Mix={Reverb_Mix}\n" +
                $"Reverb_Decay={Reverb_Decay}\n" +
                $"Reverb_Damping={Reverb_Damping}\n" +
                $"Ring_Frequency={Ring_Frequency}\n" +
                $"BitCrusher_Bits={Bit_Crush}\n" +
                $"Timbre={Timbre}\n" +
                $"Echo={Echo}\n" +
                $"Voice={Preset_Voice}";
            string targetpath = Path.Combine(folder, Name + ".txt");

            File.WriteAllText(targetpath, text);

            return targetpath;
        }

        /// <summary>
        /// Loads preset from file
        /// </summary>
        /// <param name="file">Path to preset</param>
        /// <returns>Voice preset</returns>
        public static VoicePreset FromFile(string file)
        {
            string[] lines = File.ReadAllLines(file);
            decimal pitch = decimal.Parse(lines[0].Split('=')[1]);

            string name = lines[1].Split('=')[1];

            if(lines.Length == 2)
            {
                return new VoicePreset(name, pitch);
            }

            decimal reverb_mix = decimal.Parse(lines[2].Split('=')[1]);
            decimal reverb_decay = decimal.Parse(lines[3].Split('=')[1]);
            decimal reverb_damping = decimal.Parse(lines[4].Split('=')[1]);

            if (lines.Length == 5) 
            {
                return new VoicePreset(name,
                    pitch,
                    reverb_mix: reverb_mix,
                    reverb_decay: reverb_decay,
                    reverb_damping: reverb_damping
                );
            }

            decimal ring_freq = decimal.Parse(lines[5].Split('=')[1]);
            decimal bits = decimal.Parse(lines[6].Split('=')[1]);

            if(lines.Length == 7)
            {
                return new VoicePreset(name,
                pitch,
                reverb_mix: reverb_mix,
                reverb_decay: reverb_decay,
                reverb_damping: reverb_damping,
                ring_freq: ring_freq,
                bit_Crush: bits
                );
            }

            decimal timbre = decimal.Parse(lines[7].Split('=')[1]);

            if (lines.Length == 8)
            {
                return new VoicePreset(name,
                pitch,
                reverb_mix: reverb_mix,
                reverb_decay: reverb_decay,
                reverb_damping: reverb_damping,
                ring_freq: ring_freq,
                bit_Crush: bits,
                timbre: timbre
            );
            }


            decimal echo = decimal.Parse(lines[8].Split('=')[1]);

            if (lines.Length == 9)
            {
                return new VoicePreset(name,
                pitch,
                reverb_mix: reverb_mix,
                reverb_decay: reverb_decay,
                reverb_damping: reverb_damping,
                ring_freq: ring_freq,
                bit_Crush: bits,
                timbre: timbre,
                echo: echo
                );
            }

            string voice = lines[9].Split('=')[1];

            VoicePreset preset = new VoicePreset(name,
               pitch,
               reverb_mix: reverb_mix,
               reverb_decay: reverb_decay,
               reverb_damping: reverb_damping,
               ring_freq: ring_freq,
               bit_Crush: bits,
               timbre: timbre,
               echo: echo
            );
            preset.Preset_Voice = Voice.FromString(voice);

            return preset;
        }

        public override bool Equals(object? obj)
        {
            if (obj is VoicePreset preset)
            {
                if (this.Name != preset.Name) { return false; }
                if (this.Pitch != preset.Pitch) { return false; }
                if (this.Reverb_Mix  != preset.Reverb_Mix) { return false; }
                if (this.Reverb_Decay != preset.Reverb_Decay) { return false; }
                if (this.Reverb_Damping  != preset.Reverb_Damping) { return false; }
                if (this.Ring_Frequency  != preset.Ring_Frequency) { return false; }
                if (this.Bit_Crush  != preset.Bit_Crush) { return false; }
                if (this.Timbre != preset.Timbre) { return false; }
                if(this.Echo  != preset.Echo) { return false; }

                return true;
            }
            return base.Equals(obj);
        }
    }
}
