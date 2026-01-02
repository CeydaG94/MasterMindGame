namespace MasterMindGame
{
    partial class FrmMod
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
            panel1 = new Panel();
            btnrenktahmin = new Button();
            btnsayitahmin = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnrenktahmin);
            panel1.Controls.Add(btnsayitahmin);
            panel1.Location = new Point(156, 130);
            panel1.Name = "panel1";
            panel1.Size = new Size(527, 182);
            panel1.TabIndex = 0;
            // 
            // btnrenktahmin
            // 
            btnrenktahmin.BackgroundImage = Properties.Resources.GİRİŞ_YAP__3_;
            btnrenktahmin.Location = new Point(282, 74);
            btnrenktahmin.Name = "btnrenktahmin";
            btnrenktahmin.Size = new Size(177, 54);
            btnrenktahmin.TabIndex = 1;
            btnrenktahmin.UseVisualStyleBackColor = true;
            btnrenktahmin.Click += btnrenktahmin_Click;
            // 
            // btnsayitahmin
            // 
            btnsayitahmin.BackgroundImage = Properties.Resources.GİRİŞ_YAP__2_;
            btnsayitahmin.Location = new Point(49, 74);
            btnsayitahmin.Name = "btnsayitahmin";
            btnsayitahmin.Size = new Size(174, 54);
            btnsayitahmin.TabIndex = 0;
            btnsayitahmin.UseVisualStyleBackColor = true;
            btnsayitahmin.Click += btnsayitahmin_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.GİRİŞ_YAP__4_;
            pictureBox1.Location = new Point(181, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(140, 36);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.Adsız_tasarım__3_;
            pictureBox2.Location = new Point(433, 107);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 45);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // FrmMod
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.indir__3_;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmMod";
            Text = "Mod Seçim Ekranı";
            Load += FrmMod_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnrenktahmin;
        private Button btnsayitahmin;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}