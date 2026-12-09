namespace LatencyTest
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
            device1Select = new TextBox();
            device2Select = new TextBox();
            label1 = new Label();
            label2 = new Label();
            testbutton = new Button();
            SuspendLayout();
            // 
            // device1Select
            // 
            device1Select.Location = new Point(12, 55);
            device1Select.Name = "device1Select";
            device1Select.Size = new Size(125, 27);
            device1Select.TabIndex = 0;
            // 
            // device2Select
            // 
            device2Select.Location = new Point(246, 54);
            device2Select.Name = "device2Select";
            device2Select.Size = new Size(125, 27);
            device2Select.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 11);
            label1.Name = "label1";
            label1.Size = new Size(155, 20);
            label1.TabIndex = 2;
            label1.Text = "Urządzenie wejściowe";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(268, 11);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 3;
            label2.Text = "Kabel";
            // 
            // testbutton
            // 
            testbutton.AutoSize = true;
            testbutton.Location = new Point(420, 15);
            testbutton.Name = "testbutton";
            testbutton.Size = new Size(120, 30);
            testbutton.TabIndex = 4;
            testbutton.Text = "Rozpocznij test";
            testbutton.UseVisualStyleBackColor = true;
            testbutton.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(testbutton);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(device2Select);
            Controls.Add(device1Select);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox device1Select;
        private TextBox device2Select;
        private Label label1;
        private Label label2;
        private Button testbutton;
    }
}
