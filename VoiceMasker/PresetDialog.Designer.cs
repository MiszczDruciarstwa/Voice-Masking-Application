namespace VoiceMasker
{
    partial class PresetDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Confirm_Button = new Button();
            CancelButton = new Button();
            PresetTextBox = new TextBox();
            PresetDialogLabel = new Label();
            SuspendLayout();
            // 
            // Confirm_Button
            // 
            Confirm_Button.AutoSize = true;
            Confirm_Button.FlatAppearance.BorderSize = 0;
            Confirm_Button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 70, 70);
            Confirm_Button.FlatStyle = FlatStyle.Flat;
            Confirm_Button.ForeColor = Color.White;
            Confirm_Button.Location = new Point(34, 134);
            Confirm_Button.Name = "Confirm_Button";
            Confirm_Button.Size = new Size(94, 32);
            Confirm_Button.TabIndex = 0;
            Confirm_Button.Text = "Zapisz";
            Confirm_Button.UseVisualStyleBackColor = true;
            Confirm_Button.Click += Confirm_Button_Click;
            // 
            // CancelButton
            // 
            CancelButton.AutoSize = true;
            CancelButton.FlatAppearance.BorderSize = 0;
            CancelButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 70, 70);
            CancelButton.FlatStyle = FlatStyle.Flat;
            CancelButton.ForeColor = Color.White;
            CancelButton.Location = new Point(201, 134);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(94, 32);
            CancelButton.TabIndex = 1;
            CancelButton.Text = "Anuluj";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // PresetTextBox
            // 
            PresetTextBox.Location = new Point(34, 70);
            PresetTextBox.Name = "PresetTextBox";
            PresetTextBox.Size = new Size(261, 27);
            PresetTextBox.TabIndex = 2;
            // 
            // PresetDialogLabel
            // 
            PresetDialogLabel.AutoSize = true;
            PresetDialogLabel.Font = new Font("Cascadia Mono", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            PresetDialogLabel.ForeColor = Color.White;
            PresetDialogLabel.Location = new Point(59, 23);
            PresetDialogLabel.Name = "PresetDialogLabel";
            PresetDialogLabel.Size = new Size(219, 24);
            PresetDialogLabel.TabIndex = 3;
            PresetDialogLabel.Text = "Wpisz nazwę presetu";
            // 
            // PresetDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 45);
            ClientSize = new Size(322, 183);
            Controls.Add(PresetDialogLabel);
            Controls.Add(PresetTextBox);
            Controls.Add(CancelButton);
            Controls.Add(Confirm_Button);
            MinimumSize = new Size(340, 230);
            Name = "PresetDialog";
            Text = "Wpisz nazwę presetu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Confirm_Button;
        private new Button CancelButton;
        private TextBox PresetTextBox;
        private Label PresetDialogLabel;
    }
}