namespace WinFormsApp1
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
            Lnama = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Lnama
            // 
            Lnama.AutoSize = true;
            Lnama.Location = new Point(86, 64);
            Lnama.Name = "Lnama";
            Lnama.Size = new Size(49, 20);
            Lnama.TabIndex = 0;
            Lnama.Text = "Nama";
            Lnama.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(86, 113);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 1;
            label1.Text = "Jenis Kelamin";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 159);
            label2.Name = "label2";
            label2.Size = new Size(13, 20);
            label2.TabIndex = 2;
            label2.Text = "j";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1073, 669);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Lnama);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lnama;
        private Label label1;
        private Label label2;
    }
}
