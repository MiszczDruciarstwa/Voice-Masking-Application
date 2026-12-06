using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace VoiceMasker
{
    public partial class PresetDialog : Form
    {
        /// <summary>
        /// Max allowed length of preset name
        /// </summary>
        private const int MAX_NAME_LENGTH = 30;

        /// <summary>
        /// Returns dialog result text
        /// </summary>
        public string ResultText
        {
            get
            {
                return PresetTextBox.Text;
            }
        }

        /// <summary>
        /// Returns dialog result path
        /// </summary>
        public string ResultPath
        {
            get { return Path.Combine(Form1.PresetFolderPath, ResultText + ".txt"); }
        }
        public PresetDialog()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.Manual;
            Location = new Point(700, 400);
        }

        /// <summary>
        /// Raised when "confirm" button is clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Confirm_Button_Click(object sender, EventArgs e)
        {
            // Checks if name is empty
            if (ResultText == "")
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"Pusta nazwa!",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Ckecks if string length exceeds name limit
            if(ResultText.Length > MAX_NAME_LENGTH)
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"Nazwa może być maksymalnie {MAX_NAME_LENGTH} znaków długa!",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (FileNameInvalid(ResultText, out char c))
            {
                DialogResult dialogResult = MessageBox.Show(
                     $"Nazwa: {ResultText} zawiera niedozwolony znak '{c}'!",
                     "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            // Checks if file already exists
            if (File.Exists(ResultPath))
            {
                DialogResult dialogResult = MessageBox.Show(
                     $"Preset o nazwie: {ResultText} już istnieje! Czy chcesz go nadpisać?",
                     "Ostrzeżenie", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                }
                return;
            }

            

            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// Checks if file name contains invalid chars
        /// </summary>
        /// <param name="filename">Name</param>
        /// <param name="ch">Founded invalid char</param>
        /// <returns>true if path contains invalid char, otherwise false</returns>
        private static bool FileNameInvalid(string filename, out char ch)
        {
            char[] invalidchars = Path.GetInvalidFileNameChars();
            foreach(char c in filename)
            {
                if (invalidchars.Contains(c))
                {
                    ch = c;
                    return true;
                }
            }
            ch = '\0';
            return false;
        }

        /// <summary>
        /// Raised when "cancel" button is clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
