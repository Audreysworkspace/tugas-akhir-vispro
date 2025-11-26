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
    public partial class alurdaftarbuku : Form
    {
        private string bukuDipilih;

        public alurdaftarbuku(string namaBuku)
        {
            InitializeComponent();
            bukuDipilih = namaBuku;

            // contoh: tampilkan nama buku ke label
            label1.Text = bukuDipilih;
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // Kamu boleh kosongkan atau isi terserah
        }
        private void label3_Click(object sender, EventArgs e)
        {
            // Jika tidak ingin melakukan apa-apa cukup biarkan kosong.
            // Contoh: tampilkan pesan (opsional)
            // MessageBox.Show("Label 3 diklik");
        }


        public alurdaftarbuku()
        {
            InitializeComponent();
        }
    }
}
