namespace MasterMindGame
{
    partial class FrmKayit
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
            lbladi = new Label();
            lblsoyadi = new Label();
            lbleposta = new Label();
            lbltelefon = new Label();
            btnkayitol = new Button();
            tbxad = new TextBox();
            tbxsoyad = new TextBox();
            tbxeposta = new TextBox();
            tbxtelefon = new TextBox();
            panel1 = new Panel();
            lblkullaniciadi = new Label();
            tbxkullaniciadi = new TextBox();
            lblparola = new Label();
            tbxparola = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbladi
            // 
            lbladi.AutoSize = true;
            lbladi.ForeColor = Color.White;
            lbladi.Location = new Point(30, 128);
            lbladi.Name = "lbladi";
            lbladi.Size = new Size(46, 15);
            lbladi.TabIndex = 0;
            lbladi.Text = "Adınız :";
            // 
            // lblsoyadi
            // 
            lblsoyadi.AutoSize = true;
            lblsoyadi.ForeColor = Color.White;
            lblsoyadi.Location = new Point(30, 172);
            lblsoyadi.Name = "lblsoyadi";
            lblsoyadi.Size = new Size(63, 15);
            lblsoyadi.TabIndex = 1;
            lblsoyadi.Text = "Soyadınız :";
            // 
            // lbleposta
            // 
            lbleposta.AutoSize = true;
            lbleposta.ForeColor = Color.White;
            lbleposta.Location = new Point(30, 210);
            lbleposta.Name = "lbleposta";
            lbleposta.Size = new Size(68, 15);
            lbleposta.TabIndex = 2;
            lbleposta.Text = "E-Postanız :";
            // 
            // lbltelefon
            // 
            lbltelefon.AutoSize = true;
            lbltelefon.ForeColor = Color.White;
            lbltelefon.Location = new Point(30, 255);
            lbltelefon.Name = "lbltelefon";
            lbltelefon.Size = new Size(113, 15);
            lbltelefon.TabIndex = 3;
            lbltelefon.Text = "Telefon Numaranız :";
            // 
            // btnkayitol
            // 
            btnkayitol.BackgroundImage = Properties.Resources.GİRİŞ_YAP__1_;
            btnkayitol.Location = new Point(81, 302);
            btnkayitol.Name = "btnkayitol";
            btnkayitol.Size = new Size(138, 28);
            btnkayitol.TabIndex = 4;
            btnkayitol.UseVisualStyleBackColor = true;
            btnkayitol.Click += btnkayitol_Click;
            // 
            // tbxad
            // 
            tbxad.Location = new Point(157, 120);
            tbxad.Name = "tbxad";
            tbxad.Size = new Size(100, 23);
            tbxad.TabIndex = 5;
            // 
            // tbxsoyad
            // 
            tbxsoyad.Location = new Point(157, 164);
            tbxsoyad.Name = "tbxsoyad";
            tbxsoyad.Size = new Size(100, 23);
            tbxsoyad.TabIndex = 6;
            // 
            // tbxeposta
            // 
            tbxeposta.Location = new Point(157, 202);
            tbxeposta.Name = "tbxeposta";
            tbxeposta.Size = new Size(100, 23);
            tbxeposta.TabIndex = 7;
            // 
            // tbxtelefon
            // 
            tbxtelefon.Location = new Point(157, 247);
            tbxtelefon.Name = "tbxtelefon";
            tbxtelefon.Size = new Size(100, 23);
            tbxtelefon.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(tbxparola);
            panel1.Controls.Add(lblparola);
            panel1.Controls.Add(tbxkullaniciadi);
            panel1.Controls.Add(lbladi);
            panel1.Controls.Add(btnkayitol);
            panel1.Controls.Add(lblkullaniciadi);
            panel1.Controls.Add(tbxtelefon);
            panel1.Controls.Add(tbxad);
            panel1.Controls.Add(tbxeposta);
            panel1.Controls.Add(lbltelefon);
            panel1.Controls.Add(lblsoyadi);
            panel1.Controls.Add(tbxsoyad);
            panel1.Controls.Add(lbleposta);
            panel1.Location = new Point(257, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(303, 339);
            panel1.TabIndex = 9;
            // 
            // lblkullaniciadi
            // 
            lblkullaniciadi.AutoSize = true;
            lblkullaniciadi.ForeColor = Color.White;
            lblkullaniciadi.Location = new Point(30, 35);
            lblkullaniciadi.Name = "lblkullaniciadi";
            lblkullaniciadi.Size = new Size(79, 15);
            lblkullaniciadi.TabIndex = 9;
            lblkullaniciadi.Text = "Kullanıcı Adı :";
            lblkullaniciadi.Click += label1_Click;
            // 
            // tbxkullaniciadi
            // 
            tbxkullaniciadi.Location = new Point(157, 74);
            tbxkullaniciadi.Name = "tbxkullaniciadi";
            tbxkullaniciadi.Size = new Size(100, 23);
            tbxkullaniciadi.TabIndex = 10;
            // 
            // lblparola
            // 
            lblparola.AutoSize = true;
            lblparola.ForeColor = Color.White;
            lblparola.Location = new Point(30, 82);
            lblparola.Name = "lblparola";
            lblparola.Size = new Size(46, 15);
            lblparola.TabIndex = 11;
            lblparola.Text = "Parola :";
            // 
            // tbxparola
            // 
            tbxparola.Location = new Point(157, 35);
            tbxparola.Name = "tbxparola";
            tbxparola.Size = new Size(100, 23);
            tbxparola.TabIndex = 12;
            // 
            // FrmKayit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.indir__4_;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmKayit";
            Text = "Kullanıcı Kayıt Sistemi";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lbladi;
        private Label lblsoyadi;
        private Label lbleposta;
        private Label lbltelefon;
        private Button btnkayitol;
        private TextBox tbxad;
        private TextBox tbxsoyad;
        private TextBox tbxeposta;
        private TextBox tbxtelefon;
        private Panel panel1;
        private Label lblkullaniciadi;
        private TextBox tbxkullaniciadi;
        private TextBox tbxparola;
        private Label lblparola;
    }
}