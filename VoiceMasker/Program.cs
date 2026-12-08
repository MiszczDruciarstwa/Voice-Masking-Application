using System.Globalization;

namespace VoiceMasker
{
    //  YellowDogMan.RNNoise.NET
    //  https://github.com/Yellow-Dog-Man/RNNoise.Net
    //  18.10.2026

    //  VB-Cable
    //  https://vb-audio.com/Cable/
    //  18.10.2026

    // Naudio 2.3.0
    // https://github.com/naudio/NAudio
    // 18.10.2026

    // Color Slider
    // https://github.com/fabricelacharme/ColorSlider
    // 19.10.2026
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            ApplicationConfiguration.Initialize();
            Form1 form1 = new();
            Application.Run(form1);
        }
    }
}