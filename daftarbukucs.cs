using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectTugasAkhir
{
    public partial class daftarbukucs : Form
    {
        public daftarbukucs()
        {
            InitializeComponent();
        }

        private void daftarbukucs_Load(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Kirim nama buku ke halaman alur peminjaman
            alurdaftarbuku f = new alurdaftarbuku("Ecosystem Worldwide: 2025 Edition");
            f.Show();
            this.Hide();
        }
    }
}
