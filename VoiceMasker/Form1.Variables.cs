using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace VoiceMasker
{
    class S9{}
    public partial class Form1
    {
        #region Constants

        /// <summary>
        /// Path to appdata folder
        /// </summary>
        public static readonly string AppdataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Voice Masking Application");

        /// <summary>
        /// Path to presets folder
        /// </summary>
        public static readonly string PresetFolderPath = Path.Combine(AppdataPath,"Presets");

        /// <summary>
        /// Settings folder path
        /// </summary>
        public static readonly string SettingsFolderPath = Path.Combine(AppdataPath, "Settings");

        private const decimal Pitch_MAX = 2m;
        private const decimal Pitch_MIN = 0.5m;
        private const decimal Pitch_SmallChange = 0.025m;
        #endregion

        #region Controls
        public readonly VoiceMasker voiceMasker;

        public Button DropDownOutput;
        public Button DropDownInput;
        private ContextMenuStrip InputDevices;
        private ContextMenuStrip OutputDevices;
        private ContextMenuStrip PresetMenu;

        private Button PresetDropDown;
        private Button SavePreset;
        private Button MicrophoneTest;

        private Button Voices;
        ContextMenuStrip VoiceMenu;

        private CheckBox UseDenoise;

        private Button DenoiseButton;
        private bool _denoise = true;
        private EventHandler DenoiseValueChanged;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DenoiseValue
        {
            get => _denoise;
            set
            {
                _denoise = value;
                DenoiseValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private ContainerControl VoiceSettings;
        public ColorSlider.ColorSlider PitchSlider;
        private Label PitchText;

        private Label ReverbText;
        private Label VoiceText;
        private Label RingModulationText;
        private Label BitCrusherText;

        public ColorSlider.ColorSlider ReverbMixSlider;
        public ColorSlider.ColorSlider ReverbDecaySlider;
        public ColorSlider.ColorSlider ReverbDampingSlider;

        public ColorSlider.ColorSlider EchoFeedBackSlider;

        public ColorSlider.ColorSlider RingModulationSlider;

        public ColorSlider.ColorSlider BitCrusherSlider;

        public ColorSlider.ColorSlider TimbreSlider;
        #endregion

        #region Form Variables
        public Color Settings_Background = Color.FromArgb(45, 45, 45);

        /// <summary>
        /// Font name
        /// </summary>
        public static string Font_Name = "Cascadia Mono";

        /// <summary>
        /// Font default color
        /// </summary>
        public Color Font_Color = Color.White;

        /// <summary>
        /// Sets color of button when cursor enters button
        /// </summary>
        public Color Button_MouseHoverColor = Color.FromArgb(70, 70, 70);
        public Color MicrophoneTestColor = Color.FromArgb(70, 70, 255);

        /// <summary>
        /// Button font
        /// </summary>
        public Font ButtonFont = new Font(Font_Name, 9);

        /// <summary>
        /// Sets the lowest allowed size (width, height) of window
        /// </summary>
        private readonly Size LowestSize = new Size(1050, 450);

        /// <summary>
        /// Result of initialization
        /// </summary>
        public InitResult initResult = InitResult.Successful;
        #endregion

        #region Voice Params
        /// <summary>
        /// Returns current pitch value
        /// </summary>
        private float CurrentPitch
        {
            get
            {
                return (float)PitchSlider.Value;
            }
        }

        /// <summary>
        /// Returns current reverb mix ratio
        /// </summary>
        private decimal CurrentReverbMix
        {
            get
            {
                return ReverbMixSlider.Value;
            }
        }

        /// <summary>
        /// Return current reverb decay ratio
        /// </summary>
        private decimal CurrentReverbDecay
        {
            get
            {
                return ReverbDecaySlider.Value;
            }
        }

        private decimal CurrentReverbDamping
        {
            get
            {
                return ReverbDampingSlider.Value;
            }
        }

        private decimal CurrentRingFrequency
        {
            get
            {
                return RingModulationSlider.Value;
            }
        }

        private decimal CurrentBits
        {
            get
            {
                return BitCrusherSlider.Value;
            }
        }

        private decimal CurrentTimbre
        {
            get
            {
                return TimbreSlider.Value;
            }
        }

        private decimal CurrentEcho
        {
            get
            {
                return EchoFeedBackSlider.Value;
            }
        }

        #endregion

        /// <summary>
        /// Hotkey
        /// </summary>
        private const int WM_HOTKEY = 0x0312;

        /// <summary>
        /// Registers hotkey
        /// </summary>
        /// <param name="hWnd">Handle</param>
        /// <param name="id">Hotkey id</param>
        /// <param name="fsModifiers">Modifiers</param>
        /// <param name="vk">Key</param>
        /// <returns></returns>
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        /// <summary>
        /// Unregisters hotkey
        /// </summary>
        /// <param name="hWnd">Handle</param>
        /// <param name="id">Hotkey id</param>
        /// <returns></returns>
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        /// <summary>
        /// Alt key
        /// </summary>
        private const uint MOD_ALT = 0x0001;

        /// <summary>
        /// Control key
        /// </summary>
        private const uint MOD_CONTROL = 0x0002;

        /// <summary>
        /// Shift key
        /// </summary>
        private const uint MOD_SHIFT = 0x0004;

        /// <summary>
        /// Windows key
        /// </summary>
        private const uint MOD_WIN = 0x0008;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                switch (id)
                {
                    case 0:
                        if(this.WindowState == FormWindowState.Minimized)
                        {
                            this.WindowState = FormWindowState.Normal;
                        }
                        else
                        {
                            this.WindowState = FormWindowState.Minimized;
                        }
                        break;
                }
            }
            base.WndProc(ref m);
        }
    }
}
