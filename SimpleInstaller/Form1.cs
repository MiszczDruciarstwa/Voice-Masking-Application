using System.Diagnostics;
using System.Security.Principal;
using IWshRuntimeLibrary;

namespace SimpleInstaller
{

    public partial class Form1 : Form
    {
        string DesktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        readonly string SourceFolder = Path.Combine(Application.StartupPath, "App");
        public Form1()
        {
            AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
            InitializeComponent();
            FolderPathLabel.Text = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        }

        private void ChangeFolderButton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                FolderPathLabel.Text = dialog.SelectedPath;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void InstallButton_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(SourceFolder))
            {
                MessageBox.Show($"Nie znaleziono folderu Ÿród³owego {SourceFolder}");
                Application.Exit();
            }

            if (!Directory.Exists(FolderPathLabel.Text))
            {
                MessageBox.Show("Podany folder nie istnieje!");
                Application.Exit();
            }

            Directory.CreateDirectory(
                FolderPathLabel.Text + "\\Voice Masking Application");
            string direct = FolderPathLabel.Text + "\\Voice Masking Application";
            int l = Directory.GetFiles(SourceFolder).Length;
            int i = 1;
            foreach (string file in Directory.GetFiles(SourceFolder))
            {
                FileInfo fileInfo = new FileInfo(file);
                string target = direct + "\\" + fileInfo.Name;
                Debug.WriteLine(direct);
                Debug.WriteLine(target);
                System.IO.File.Copy(file, target);
                ST.Text = $"Postêp: {i}/{l}";
                i++;
            }

            if (ShortCutCheckbox.Checked)
            {
                CreateShortcut(direct);
            }
            MessageBox.Show("Aplikacja zosta³a zainstalowana!");
            Application.Exit();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CreateShortcut(string path)
        {
            object shDesktop = (object)"Desktop";
            WshShell shell = new WshShell();
            string shortcutAddress = (string)shell.SpecialFolders.Item(ref shDesktop) + @"\VoiceMasker.lnk";
            IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutAddress);
            shortcut.Description = "New shortcut";
            shortcut.TargetPath = path + @"\VoiceMasker.exe";
            shortcut.Save();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
