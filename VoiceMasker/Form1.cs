 #pragma warning disable
using NAudio;
using NAudio.CoreAudioApi;
using NAudio.Mixer;
using NAudio.SoundFont;
using NAudio.Wave;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Forms;
using VoiceMasker.SpecialEffects;

namespace VoiceMasker
{
    public partial class Form1 : Form
    {
        [ExperimentalAttribute("LightDarkModeSwitch")]
        private bool DarkMode { get; set; }

        private const int DeviceButtonWidth = 380;
        public Form1()
        {
            DarkMode = false;
            this.Width = LowestSize.Width;
            InitializeComponent();
            if (!DarkMode)
            {
                this.BackColor = Color.FromArgb(243, 243, 243);
                Settings_Background = Color.FromArgb(232, 236, 242);
                Font_Color = Color.FromArgb(28, 28, 30);                  
                Button_MouseHoverColor = Color.FromArgb(0, 103, 192);     
                MicrophoneTestColor = Color.FromArgb(216, 59, 1);
            }
            
            #region Presets Directory
            // Checks if preset directory exists
            if (!Directory.Exists(PresetFolderPath))
            {
                Directory.CreateDirectory(PresetFolderPath);

                // Default presets
                VoicePreset man = new VoicePreset("Męski", 0.75m, timbre: 2.0m);
                man.ToFile();
                VoicePreset woman = new VoicePreset("Żeński", 1.75m);
                woman.ToFile();
            }

            #endregion

            #region Settings
            if (!Directory.Exists(SettingsFolderPath))
            {
                Directory.CreateDirectory(SettingsFolderPath);
            }
            #endregion

            #region Voice Masker Initialization
            try { voiceMasker = new(); }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            

            // Checks if virtual cable was found
            if (voiceMasker.Virtual_Cable == null)
            {
                var result = MessageBox.Show(
                    "Nie znaleziono wirtualnego kabla (VB-Cable)! Upewnij się, że VB-Cable jest poprawnie zainstalowany! Jest on niezbędny do udostępniania dźwięku innym aplikacjom. Pamiętaj by zrestartować komputer po instalacji! \n Czy chcesz przejść na stronę VB-Cable?",
                    this.Text,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if(result == DialogResult.Yes)
                {
                    try
                    {
                        string url = "https://vb-audio.com/Cable/";
                        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Nie udało się otworzyć przeglądarki: {ex.Message}", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            #endregion

            #region Input Devices Menu
            DropDownInput = new Button()
            {
                Text = "Wybierz urządzenie wejściowe",
                Left = 10,
                Top = 10,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont,
                Width = DeviceButtonWidth
            };
            DropDownInput.Click += OnInputButtonClick;
            this.Controls.Add(DropDownInput);

            InputDevices = new() {
                AutoSize = true,
            };
            PrepareInputDevices();
            InputDevices.Hide();
            LoadInputDevice();
            #endregion

            #region Output Devices Menu

            DropDownOutput = new Button()
            {
                Text = "Wybierz urządzenie wyjściowe",
                Left = 10,
                Top = 45,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont,
                Width = DeviceButtonWidth
            };

            DropDownOutput.Click += (s, e) => {
                Button btn = (Button)s;
                OutputDevices.Show(btn, new Point(0, btn.Height));
            };
            this.Controls.Add(DropDownOutput);

            OutputDevices = new() { AutoSize = true };
            PrepareOutputDevices();
            LoadOutputDevice();
            OutputDevices.Hide();
            #endregion

            #region SavePreset
            SavePreset = new()
            {
                Text = "Zapisz preset",
                Left = 400,
                Top = 45,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance = {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont,
                Enabled = false
            };

            SavePreset.Click += OnSavePreset;

            this.Controls.Add(SavePreset);
            #endregion

            #region Preset Menu
            PresetMenu = new();
            
            PresetDropDown = new()
            {
                Text = "Wybierz preset",
                Left = 400,
                Top = 10,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance = {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont
            };

            PreparePresets();
            ApplyPreset((VoicePreset)PresetMenu.Items[0].Tag);
            PresetMenu.Hide();

            PresetDropDown.Click += (s, e) => {
                Button btn = (Button)s;
                PresetMenu.Show(btn, new Point(0, btn.Height));
            };
            

            this.Controls.Add(PresetDropDown);
            #endregion

            #region Denoise Enable/Disable
            DenoiseButton = new()
            {
                Left = 550,
                Top = 47,
                Text = "Bramka szumów: Wł",
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont,
                BackColor = MicrophoneTestColor
            };
            DenoiseValue = true;
            DenoiseButton.Click += (s, e) => 
            {
                DenoiseValue = !DenoiseValue;
                voiceMasker.AiDenoise = DenoiseValue;
            };

            DenoiseValueChanged += (s, e) => 
            {
                if (DenoiseValue)
                {
                    DenoiseButton.Text = "Bramka szumów: Wł";
                    DenoiseButton.BackColor = MicrophoneTestColor;
                }
                else
                {
                    DenoiseButton.Text = "Bramka szumów: Wył";
                    DenoiseButton.BackColor = this.BackColor;
                }
            };

            Controls.Add(DenoiseButton);
            #endregion

            #region Voice Menu
            VoiceMenu = new();

            VoiceMenu.Hide();
            Voices = new()
            {
                Left = 730,
                Top = 47,
                Text = "Głos: Domyślny",
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont,
            };

            Voices.Click += (s, e) => {
                Button btn = (Button)s;
                VoiceMenu.Show(btn, new Point(0, btn.Height));
            };
            PrepareVoices();

            Controls.Add(Voices);

            #endregion

            #region Microphone Test
            MicrophoneTest = new()
            {
                Text = "Test mikrofonu",
                Left = 730,
                Top = 10,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Font_Color,
                FlatAppearance = {
                    BorderSize = 0,
                    MouseOverBackColor = Button_MouseHoverColor
                },
                Font = ButtonFont
            };

            MicrophoneTest.Click += (s, e) => 
            {
                if (voiceMasker.Microphone_Test)
                {
                    //Ending test
                    MicrophoneTest.Text = "Test mikrofonu";
                    MicrophoneTest.BackColor = this.BackColor;
                    voiceMasker.EndMicrophoneTest();
                    //Debug.WriteLine("Zakończenie testu mikrofonu");
                }
                else if(!voiceMasker.Microphone_Test)
                {
                    //Starting test
                    MicrophoneTest.Text = "Zakończ test";
                    MicrophoneTest.BackColor = MicrophoneTestColor;
                    voiceMasker.StartMicrophoneTest();
                    //Debug.WriteLine("Rozpoczęcie testu mikrofonu");
                }
            };

            this.Controls.Add(MicrophoneTest);
            #endregion

            #region Voice Settings
            VoiceSettings = new()
            {
                Top = 80,
                Width = this.Width,
                AutoScroll = true,
                BackColor = Settings_Background,
            };

            //Prevents artifacts during scrolling
            VoiceSettings.Scroll += (s, e) => 
            {
                VoiceSettings.Update();
            };

            ResizeVoiceSettings();
            
            this.Controls.Add(VoiceSettings);

            VoiceText = new() 
            {
                Top = 140,
                Left = this.Width / 2 - 100,
                Text = "Ustawienia głosu",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12),
            };
            VoiceSettings.Controls.Add(VoiceText);

            PitchText = new()
            {
                Top = 10,
                Text = "Wysokość",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            };
            VoiceSettings.Controls.Add(PitchText);

            PitchSlider = new()
            {
                Top = 40,
                Left = 10,
                Width = this.Width - 50,
                Height = 100,
                TickStyle = TickStyle.Both,
                Minimum = Pitch_MIN,
                Maximum = Pitch_MAX,
                Value = 0.75m,
                BackColor = Settings_Background,
                SmallChange = Pitch_SmallChange,
                ForeColor = Font_Color,
                ShowSmallScale = true,
                ScaleDivisions = CalculatePitchScaleDivisions(),
                Orientation = Orientation.Horizontal,
                BarThickness = 2.5f,
                OffsetR = 10,
                OffsetL = 10,
                Font = new Font(Font_Name, 9)
            };

            PitchSlider.ValueChanged += (s, e) => {
                voiceMasker.SetPitch(CurrentPitch);
            };
            VoiceSettings.Controls.Add(PitchSlider);
            VoiceSettings.Controls.Add(new Label()
            {
                Top = 180,
                Text = "Barwa",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            TimbreSlider = CreateSlider(-2m, 2m, 0.08m);
            TimbreSlider.ValueChanged += (s, e) =>
            {
                voiceMasker.SetTimbre((float)TimbreSlider.Value);
            };

            VoiceSettings.Controls.Add(TimbreSlider);

            VoiceSettings.Controls.Add(new Label()
            {
                Top = 180,
                Text = "Echo",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            EchoFeedBackSlider = CreateSlider(0m, 1m, 0.02m);

            EchoFeedBackSlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetEcho_Feedback(
                    (float)EchoFeedBackSlider.Value);
            };

            VoiceSettings.Controls.Add(EchoFeedBackSlider);

            ReverbText = new Label()
            {
                Top = 140,
                Left = this.Width / 2 - 45,
                Text = "Pogłos",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12),
            };

            VoiceSettings.Controls.Add(ReverbText);

            VoiceSettings.Controls.Add(new Label() {
                Top = 180,
                Text = "Miks",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            ReverbMixSlider = CreateSlider(0m, 1m, 0.02m);

            ReverbMixSlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetReverb_Mix(
                    (float)ReverbMixSlider.Value);
            };

            VoiceSettings.Controls.Add(ReverbMixSlider);

            VoiceSettings.Controls.Add(new Label()
            {
                Top = 300,
                Text = "Czas pogłosu",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            ReverbDecaySlider = CreateSlider(0m, 1m, 0.02m);

            ReverbDecaySlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetReverb_Decay(
                    (float)ReverbDecaySlider.Value);
            };

            VoiceSettings.Controls.Add(ReverbDecaySlider);

            VoiceSettings.Controls.Add(new Label()
            {
                Top = 420,
                Text = "Tłumienie wysokich tonów",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            ReverbDampingSlider = CreateSlider(0m, 1m, 0.02m);

            ReverbDampingSlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetReverb_Damping(
                    (float)ReverbDampingSlider.Value);
            };

            VoiceSettings.Controls.Add(ReverbDampingSlider);

            RingModulationText = new Label()
            {
                Top = 140,
                Left = this.Width / 2 - 45,
                Text = "Modulacja pierścieniowa",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12),
            };
            VoiceSettings.Controls.Add(RingModulationText);

            VoiceSettings.Controls.Add(new Label()
            {
                Top = 550,
                Text = "Częstotliwość docelowa",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            RingModulationSlider = CreateSlider(0m, 100m, 2m);

            RingModulationSlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetRingFrequency(
                    (float)RingModulationSlider.Value);
            };

            VoiceSettings.Controls.Add(RingModulationSlider);

            BitCrusherText = new()
            {
                Top = 140,
                Left = this.Width / 2 - 45,
                Text = "Bit Crusher",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12),
            };
            VoiceSettings.Controls.Add(BitCrusherText);
            VoiceSettings.Controls.Add(new Label()
            {
                Top = 550,
                Text = "Docelowe bity",
                AutoSize = true,
                ForeColor = Font_Color,
                Font = new Font(Font_Name, 12)
            });

            BitCrusherSlider = new()
            {
                Top = 580,
                Left = 10,
                Width = this.Width - 50,
                Height = 100,
                TickStyle = TickStyle.Both,
                Minimum = 0.0m,
                Maximum = 16.0m,
                SmallChange = 1.0m,
                ShowSmallScale = true,
                ScaleDivisions = 16,
                BackColor = Settings_Background,
                Orientation = Orientation.Horizontal,
                BarThickness = 2.5f,
                OffsetR = 10,
                OffsetL = 10,
                Font = new Font(Font_Name, 9),
                Value = 0.0m,
                ForeColor = Font_Color,
            };

            BitCrusherSlider.ValueChanged += (s, e) => {
                voiceMasker.effectEngine.SetBits(
                    (int)BitCrusherSlider.Value);
            };

            VoiceSettings.Controls.Add(BitCrusherSlider);

            VoiceSettings.AutoScrollMinSize = new Size(450, CreateVoiceSettings() + 30);
            
            DisableVoiceMenu();
            #endregion

            //Centering labels
            ReverbText.Left = this.Width / 2 - ReverbText.Width / 2;
            VoiceText.Left = this.Width / 2 - VoiceText.Width / 2;
            RingModulationText.Left = this.Width / 2 - RingModulationText.Width/2;
            BitCrusherText.Left = this.Width / 2 - BitCrusherText.Width / 2;

            this.DoubleBuffered = true;
            this.MinimumSize = LowestSize;
            this.Resize += OnResize;
            OnResize(EventArgs.Empty);
            //Registering Windows + Shift + D shortcut
            RegisterHotKey(this.Handle, 0, MOD_WIN | MOD_SHIFT, (uint)Keys.D);

            voiceMasker.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, 0);
            voiceMasker?.StopMasking();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Creates new slider
        /// </summary>
        /// <param name="min">Minimal value</param>
        /// <param name="max">Maximal value</param>
        /// <param name="smallChange">Small change</param>
        /// <param name="value">Default value</param>
        /// <returns>New slider</returns>
        private ColorSlider.ColorSlider CreateSlider(
            decimal min, decimal max, decimal smallChange, decimal value = 0m)
        {
            return new ColorSlider.ColorSlider()
            {
                Top = 200,
                Left = 10,
                Width = this.Width - 50,
                Height = 100,
                TickStyle = TickStyle.Both,
                Minimum = min,
                Maximum = max,
                SmallChange = smallChange,
                ShowSmallScale = true,
                BackColor = Settings_Background,
                Orientation = Orientation.Horizontal,
                BarThickness = 2.5f,
                OffsetR = 10,
                OffsetL = 10,
                Font = new Font(Font_Name, 9),
                Value = value,
                ForeColor = Font_Color,
            };
        }

        /// <summary>
        /// Disables voice settings
        /// </summary>
        private void DisableVoiceMenu()
        {
            foreach(Control c in VoiceSettings.Controls)
            {
                if(c is Label) { continue; }
                c.Enabled = false;
            }
        }

        /// <summary>
        /// Enables voice settings
        /// </summary>
        private void EnableVoiceMenu()
        {
            foreach (Control c in VoiceSettings.Controls)
            {
                c.Enabled = true;
            }
        }

        /// <summary>
        /// Prepares voices
        /// </summary>
        private void PrepareVoices()
        {
            VoiceMenu.Items.Clear();
            ToolStripItem def = VoiceMenu.Items.Add("Domyślny");
            def.Tag = new DefaultVoice();
            def.Click += VoiceClicked;

            ToolStripItem alien = VoiceMenu.Items.Add("Kosmita");
            alien.Tag = new Alien();
            alien.Click += VoiceClicked;

            ToolStripItem tremolo = VoiceMenu.Items.Add("Tremolo");
            tremolo.Tag = new Tremolo();
            tremolo.Click += VoiceClicked;
        }

        private void VoiceClicked(object? sender, EventArgs e)
        {
            ToolStripItem item = (ToolStripItem)sender;
            Voices.Text = "Głos: " + item.Text;
            voiceMasker.SetVoice((Voice)item.Tag);
        }

        /// <summary>
        /// Returns default audio input device
        /// </summary>
        /// <returns>Default audio input device</returns>
        public static MMDevice GetDefaultInputDevice()
        {
            return new MMDeviceEnumerator().GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
        }

        /// <summary>
        /// Returns default audio output device
        /// </summary>
        /// <returns>Default audio output device</returns>
        public static MMDevice GetDefaultOutputDevice()
        {
            return new MMDeviceEnumerator().GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        }

        /// <summary>
        /// Gets list of input devices
        /// </summary>
        /// <returns>MMDevice collection of input devices</returns>
        public static MMDeviceCollection GetInputDevices()
        {
            return new MMDeviceEnumerator().
                EnumerateAudioEndPoints(DataFlow.Capture,
                DeviceState.Active);
        }

        /// <summary>
        /// Gets list of output devices
        /// </summary>
        /// <returns>MMDevice collection of output devices</returns>
        public static MMDeviceCollection GetOutputDevices() 
        {
            return new MMDeviceEnumerator().
                EnumerateAudioEndPoints(DataFlow.Render,
                DeviceState.Active);
        }
    }

    public enum InitResult {Successful, Unsuccessful }
}