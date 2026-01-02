namespace MasterMindGame
{
    partial class Frmrenktahmin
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
            btnKirmizi = new Button();
            btnMavi = new Button();
            btnYesil = new Button();
            btnSari = new Button();
            btnTahminEt = new Button();
            btnTemizle = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            tbxTahmin = new TextBox();
            label2 = new Label();
            lblkalanhak = new Label();
            lbxSonuc = new ListBox();
            panel3 = new Panel();
            dgvSkorlar = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).BeginInit();
            SuspendLayout();
            // 
            // btnKirmizi
            // 
            btnKirmizi.BackColor = Color.Red;
            btnKirmizi.Location = new Point(21, 27);
            btnKirmizi.Name = "btnKirmizi";
            btnKirmizi.Size = new Size(75, 48);
            btnKirmizi.TabIndex = 0;
            btnKirmizi.Text = "K";
            btnKirmizi.UseVisualStyleBackColor = false;
            btnKirmizi.Click += RenkButonu_Click;
            // 
            // btnMavi
            // 
            btnMavi.BackColor = Color.Blue;
            btnMavi.Location = new Point(102, 27);
            btnMavi.Name = "btnMavi";
            btnMavi.Size = new Size(75, 47);
            btnMavi.TabIndex = 1;
            btnMavi.Text = "M";
            btnMavi.UseVisualStyleBackColor = false;
            btnMavi.Click += RenkButonu_Click;
            // 
            // btnYesil
            // 
            btnYesil.BackColor = Color.Lime;
            btnYesil.Location = new Point(183, 25);
            btnYesil.Name = "btnYesil";
            btnYesil.Size = new Size(75, 47);
            btnYesil.TabIndex = 2;
            btnYesil.Text = "Y";
            btnYesil.UseVisualStyleBackColor = false;
            btnYesil.Click += RenkButonu_Click;
            // 
            // btnSari
            // 
            btnSari.BackColor = Color.Yellow;
            btnSari.Location = new Point(264, 25);
            btnSari.Name = "btnSari";
            btnSari.Size = new Size(75, 47);
            btnSari.TabIndex = 3;
            btnSari.Text = "S";
            btnSari.UseVisualStyleBackColor = false;
            btnSari.Click += RenkButonu_Click;
            // 
            // btnTahminEt
            // 
            btnTahminEt.BackgroundImage = Properties.Resources.indir3;
            btnTahminEt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTahminEt.ForeColor = Color.White;
            btnTahminEt.Location = new Point(35, 11);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(121, 39);
            btnTahminEt.TabIndex = 4;
            btnTahminEt.Text = "TAHMİN ET";
            btnTahminEt.UseVisualStyleBackColor = true;
            btnTahminEt.Click += btnTahminEt_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.BackgroundImage = Properties.Resources.indir__4_;
            btnTemizle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(183, 12);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(121, 38);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(btnKirmizi);
            panel1.Controls.Add(btnMavi);
            panel1.Controls.Add(btnYesil);
            panel1.Controls.Add(btnSari);
            panel1.Location = new Point(221, 300);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 100);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnTemizle);
            panel2.Controls.Add(btnTahminEt);
            panel2.Location = new Point(241, 421);
            panel2.Name = "panel2";
            panel2.Size = new Size(318, 63);
            panel2.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 15);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 8;
            label1.Text = "TAHMİNİNİZ :";
            // 
            // tbxTahmin
            // 
            tbxTahmin.Location = new Point(87, 12);
            tbxTahmin.Name = "tbxTahmin";
            tbxTahmin.ReadOnly = true;
            tbxTahmin.Size = new Size(100, 23);
            tbxTahmin.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 62);
            label2.Name = "label2";
            label2.Size = new Size(133, 15);
            label2.TabIndex = 10;
            label2.Text = "Kalan Tahmin Hakkınız :";
            // 
            // lblkalanhak
            // 
            lblkalanhak.AutoSize = true;
            lblkalanhak.Location = new Point(139, 62);
            lblkalanhak.Name = "lblkalanhak";
            lblkalanhak.Size = new Size(38, 15);
            lblkalanhak.TabIndex = 11;
            lblkalanhak.Text = "label3";
            // 
            // lbxSonuc
            // 
            lbxSonuc.FormattingEnabled = true;
            lbxSonuc.ItemHeight = 15;
            lbxSonuc.Location = new Point(301, 200);
            lbxSonuc.Name = "lbxSonuc";
            lbxSonuc.Size = new Size(202, 94);
            lbxSonuc.TabIndex = 12;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Lavender;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(tbxTahmin);
            panel3.Controls.Add(lblkalanhak);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(214, 72);
            panel3.Name = "panel3";
            panel3.Size = new Size(367, 100);
            panel3.TabIndex = 13;
            // 
            // dgvSkorlar
            // 
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkorlar.Location = new Point(525, 43);
            dgvSkorlar.Name = "dgvSkorlar";
            dgvSkorlar.Size = new Size(240, 150);
            dgvSkorlar.TabIndex = 14;
            // 
            // Frmrenktahmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.indir__1_;
            ClientSize = new Size(796, 496);
            Controls.Add(dgvSkorlar);
            Controls.Add(panel3);
            Controls.Add(lbxSonuc);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Frmrenktahmin";
            Text = "RENK TAHMİN OYUNU";
            Load += Frmrenktahmin_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnKirmizi;
        private Button btnMavi;
        private Button btnYesil;
        private Button btnSari;
        private Button btnTahminEt;
        private Button btnTemizle;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private TextBox tbxTahmin;
        private Label label2;
        private Label lblkalanhak;
        private ListBox lbxSonuc;
        private Panel panel3;
        private DataGridView dgvSkorlar;
    }
}