using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MasterMindGame
{
    public partial class FrmMod : Form
    {
        public FrmMod()
        {
            InitializeComponent();
        }

        private void FrmMod_Load(object sender, EventArgs e)
        {

        }

        private void btnsayitahmin_Click(object sender, EventArgs e)
        {
            Frmsayitahmin frmsayitahmin = new Frmsayitahmin(3);
            frmsayitahmin.Show();
            this.Hide();
        }

        private void btnrenktahmin_Click(object sender, EventArgs e)
        {
            Frmrenktahmin frmrenktahmin = new Frmrenktahmin();
            frmrenktahmin.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
