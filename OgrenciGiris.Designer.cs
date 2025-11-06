namespace KütüphaneTakipProgramı
{
    partial class OgrenciGiris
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
            label1 = new Label();
            txtemail = new TextBox();
            label2 = new Label();
            txtsifre = new TextBox();
            btnGiris = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(86, 65);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "E-Mail";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(176, 61);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(159, 27);
            txtemail.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 138);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 2;
            label2.Text = "Şifre";
            // 
            // txtsifre
            // 
            txtsifre.Location = new Point(176, 131);
            txtsifre.Name = "txtsifre";
            txtsifre.Size = new Size(159, 27);
            txtsifre.TabIndex = 3;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(86, 199);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(249, 29);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // OgrenciGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 325);
            Controls.Add(btnGiris);
            Controls.Add(txtsifre);
            Controls.Add(label2);
            Controls.Add(txtemail);
            Controls.Add(label1);
            Name = "OgrenciGiris";
            Text = "Öğrenci Giriş Ekranı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtemail;
        private Label label2;
        private TextBox txtsifre;
        private Button btnGiris;
    }
}
