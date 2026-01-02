namespace MasterMindGame
{
    partial class FrmGiris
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
            lblkullaniciadi = new Label();
            lblparola = new Label();
            tbxad = new TextBox();
            tbxparola = new TextBox();
            btnkullanicigiris = new Button();
            lnklblkayitol = new LinkLabel();
            linkLabel2 = new LinkLabel();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblkullaniciadi
            // 
            lblkullaniciadi.AutoSize = true;
            lblkullaniciadi.Location = new Point(27, 49);
            lblkullaniciadi.Name = "lblkullaniciadi";
            lblkullaniciadi.Size = new Size(79, 15);
            lblkullaniciadi.TabIndex = 0;
            lblkullaniciadi.Text = "Kullanıcı Adı :";
            // 
            // lblparola
            // 
            lblparola.AutoSize = true;
            lblparola.Location = new Point(27, 114);
            lblparola.Name = "lblparola";
            lblparola.Size = new Size(46, 15);
            lblparola.TabIndex = 1;
            lblparola.Text = "Parola :";
            // 
            // tbxad
            // 
            tbxad.Location = new Point(148, 41);
            tbxad.Name = "tbxad";
            tbxad.Size = new Size(100, 23);
            tbxad.TabIndex = 2;
            // 
            // tbxparola
            // 
            tbxparola.Location = new Point(148, 106);
            tbxparola.Name = "tbxparola";
            tbxparola.Size = new Size(100, 23);
            tbxparola.TabIndex = 3;
            // 
            // btnkullanicigiris
            // 
            btnkullanicigiris.BackgroundImage = Properties.Resources.GİRİŞ_YAP;
            btnkullanicigiris.Location = new Point(64, 185);
            btnkullanicigiris.Name = "btnkullanicigiris";
            btnkullanicigiris.Size = new Size(150, 39);
            btnkullanicigiris.TabIndex = 4;
            btnkullanicigiris.UseVisualStyleBackColor = true;
            btnkullanicigiris.Click += btnkullanicigiris_Click;
            // 
            // lnklblkayitol
            // 
            lnklblkayitol.AutoSize = true;
            lnklblkayitol.BackColor = Color.Silver;
            lnklblkayitol.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lnklblkayitol.Location = new Point(255, 354);
            lnklblkayitol.Name = "lnklblkayitol";
            lnklblkayitol.Size = new Size(145, 15);
            lnklblkayitol.TabIndex = 5;
            lnklblkayitol.TabStop = true;
            lnklblkayitol.Text = "Henüz kayıt olmadınız mı?";
            lnklblkayitol.LinkClicked += linkLabel1_LinkClicked;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = Color.Silver;
            linkLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            linkLabel2.Location = new Point(704, 416);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(74, 15);
            linkLabel2.TabIndex = 6;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Admine Özel";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(tbxad);
            panel1.Controls.Add(tbxparola);
            panel1.Controls.Add(lblkullaniciadi);
            panel1.Controls.Add(btnkullanicigiris);
            panel1.Controls.Add(lblparola);
            panel1.Location = new Point(255, 64);
            panel1.Name = "panel1";
            panel1.Size = new Size(265, 278);
            panel1.TabIndex = 7;
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.indir;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(linkLabel2);
            Controls.Add(lnklblkayitol);
            Name = "FrmGiris";
            Text = "Kullanıcı Giriş Sistemi";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblkullaniciadi;
        private Label lblparola;
        private TextBox tbxad;
        private TextBox tbxparola;
        private Button btnkullanicigiris;
        private LinkLabel lnklblkayitol;
        private LinkLabel linkLabel2;
        private Panel panel1;
    }
}
