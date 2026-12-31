namespace SimpleInstaller
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ChangeFolderButton = new Button();
            FolderPathLabel = new Label();
            Cancel = new Button();
            InstallButton = new Button();
            label1 = new Label();
            ShortCutCheckbox = new CheckBox();
            ST = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // ChangeFolderButton
            // 
            ChangeFolderButton.Location = new Point(12, 99);
            ChangeFolderButton.Name = "ChangeFolderButton";
            ChangeFolderButton.Size = new Size(139, 29);
            ChangeFolderButton.TabIndex = 0;
            ChangeFolderButton.Text = "Zmień folder";
            ChangeFolderButton.UseVisualStyleBackColor = true;
            ChangeFolderButton.Click += ChangeFolderButton_Click;
            // 
            // FolderPathLabel
            // 
            FolderPathLabel.AutoSize = true;
            FolderPathLabel.Location = new Point(12, 63);
            FolderPathLabel.Name = "FolderPathLabel";
            FolderPathLabel.Size = new Size(50, 20);
            FolderPathLabel.TabIndex = 1;
            FolderPathLabel.Text = "label1";
            // 
            // Cancel
            // 
            Cancel.Location = new Point(12, 409);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(94, 29);
            Cancel.TabIndex = 2;
            Cancel.Text = "Anuluj";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // InstallButton
            // 
            InstallButton.Location = new Point(694, 409);
            InstallButton.Name = "InstallButton";
            InstallButton.Size = new Size(94, 29);
            InstallButton.TabIndex = 3;
            InstallButton.Text = "Instaluj";
            InstallButton.UseVisualStyleBackColor = true;
            InstallButton.Click += InstallButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(245, 20);
            label1.TabIndex = 4;
            label1.Text = "Aplikacja zostanie zainstalowana w:";
            label1.Click += label1_Click;
            // 
            // ShortCutCheckbox
            // 
            ShortCutCheckbox.AutoSize = true;
            ShortCutCheckbox.Checked = true;
            ShortCutCheckbox.CheckState = CheckState.Checked;
            ShortCutCheckbox.Location = new Point(12, 179);
            ShortCutCheckbox.Name = "ShortCutCheckbox";
            ShortCutCheckbox.Size = new Size(191, 24);
            ShortCutCheckbox.TabIndex = 5;
            ShortCutCheckbox.Text = "Utwórz skrót na pulpicie";
            ShortCutCheckbox.UseVisualStyleBackColor = true;
            // 
            // ST
            // 
            ST.AutoSize = true;
            ST.Location = new Point(147, 413);
            ST.Name = "ST";
            ST.Size = new Size(60, 20);
            ST.TabIndex = 6;
            ST.Text = "Postęp: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 146);
            label2.Name = "label2";
            label2.Size = new Size(405, 20);
            label2.TabIndex = 7;
            label2.Text = "Zostanie utworzony nowy folder: Voice Masking Application";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(ST);
            Controls.Add(ShortCutCheckbox);
            Controls.Add(label1);
            Controls.Add(InstallButton);
            Controls.Add(Cancel);
            Controls.Add(FolderPathLabel);
            Controls.Add(ChangeFolderButton);
            Name = "Form1";
            Text = "Instalator Aplikacji do maskowania głosu";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ChangeFolderButton;
        private Label FolderPathLabel;
        private Button Cancel;
        private Button InstallButton;
        private Label label1;
        private CheckBox ShortCutCheckbox;
        private Label ST;
        private Label label2;
    }
}
