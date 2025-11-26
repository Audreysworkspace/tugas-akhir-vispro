using System;
using System.Windows.Forms;

namespace ProjectTugasAkhir
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // kosong juga tidak apa-apa
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // kosong juga boleh
        }
        private void button4_Click(object sender, EventArgs e)
        {
            // kosong pun boleh
        }
        private void groupBox4_Enter(object sender, EventArgs e)
        {
            // kosong juga boleh
        }

        // ==== MENU HOME ====
        private void btnHome_Click(object sender, EventArgs e)
        {
            Form1 dashboard = new Form1();
            dashboard.Show();
            this.Hide();
        }

        // ==== MENU DAFTAR DIPINJAM ====
        private void btnDaftarDipinjam_Click(object sender, EventArgs e)
        {
            Daftar_Dipinjam f = new Daftar_Dipinjam();
            f.Show();
            this.Hide();
        }

        // ==== MENU DAFTAR BUKU ====
        private void btnDaftarBuku_Click(object sender, EventArgs e)
        {
            daftarbukucs f = new daftarbukucs();
            f.Show();
            this.Hide();
        }

        // ==== MENU RIWAYAT ====
        private void btnRiwayat_Click(object sender, EventArgs e)
        {
            Riwayat f = new Riwayat();
            f.Show();
            this.Hide();
        }

        // ==== MENU LOGOUT ====
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Yakin ingin logout?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            daftarbukucs formDaftar = new daftarbukucs();
            formDaftar.Show();
            this.Hide();
        }
    }
}
