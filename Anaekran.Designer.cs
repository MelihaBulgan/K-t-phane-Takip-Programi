namespace KütüphaneTakipProgramı.Business
{
    partial class Anaekran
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
            label1 = new Label();
            txtKitapadi = new TextBox();
            label2 = new Label();
            txtYazaradi = new TextBox();
            label3 = new Label();
            txtYayınevi = new TextBox();
            label4 = new Label();
            txtYil = new TextBox();
            btnAra = new Button();
            dgListe = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgListe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 35);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Kitap Adı";
            // 
            // txtKitapadi
            // 
            txtKitapadi.Location = new Point(151, 28);
            txtKitapadi.Name = "txtKitapadi";
            txtKitapadi.Size = new Size(153, 27);
            txtKitapadi.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 82);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 2;
            label2.Text = "Yazar Adı";
            // 
            // txtYazaradi
            // 
            txtYazaradi.Location = new Point(151, 82);
            txtYazaradi.Name = "txtYazaradi";
            txtYazaradi.Size = new Size(153, 27);
            txtYazaradi.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(334, 32);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 4;
            label3.Text = "Yayın Evi";
            // 
            // txtYayınevi
            // 
            txtYayınevi.Location = new Point(431, 28);
            txtYayınevi.Name = "txtYayınevi";
            txtYayınevi.Size = new Size(140, 27);
            txtYayınevi.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(340, 85);
            label4.Name = "label4";
            label4.Size = new Size(25, 20);
            label4.TabIndex = 6;
            label4.Text = "Yıl";
            // 
            // txtYil
            // 
            txtYil.Location = new Point(431, 85);
            txtYil.Name = "txtYil";
            txtYil.Size = new Size(140, 27);
            txtYil.TabIndex = 7;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(611, 32);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(135, 83);
            btnAra.TabIndex = 8;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgListe
            // 
            dgListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgListe.Location = new Point(49, 210);
            dgListe.Name = "dgListe";
            dgListe.RowHeadersWidth = 51;
            dgListe.Size = new Size(697, 188);
            dgListe.TabIndex = 9;
            // 
            // Anaekran
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgListe);
            Controls.Add(btnAra);
            Controls.Add(txtYil);
            Controls.Add(label4);
            Controls.Add(txtYayınevi);
            Controls.Add(label3);
            Controls.Add(txtYazaradi);
            Controls.Add(label2);
            Controls.Add(txtKitapadi);
            Controls.Add(label1);
            Name = "Anaekran";
            Text = "Anaekran";
            ((System.ComponentModel.ISupportInitialize)dgListe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtKitapadi;
        private Label label2;
        private TextBox txtYazaradi;
        private Label label3;
        private TextBox txtYayınevi;
        private Label label4;
        private TextBox txtYil;
        private Button btnAra;
        private DataGridView dgListe;
    }
}