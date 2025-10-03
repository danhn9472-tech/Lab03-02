using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class Themsv : Form
    {
        public string MSSV { get; set; }
        public string StudentName { get; set; }
        public string DiemTB { get; set; }
        public string Khoa { get; set; }
        public Themsv()
        {
            InitializeComponent();
            cmbKhoa.SelectedIndex = 0;
        }

        private void Themsv_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Gán giá trị từ controls vào properties
            MSSV = txtMSSV.Text;
            StudentName = txtName.Text;
            DiemTB = txtDiemTB.Text;
            Khoa = cmbKhoa.Text;

            this.DialogResult = DialogResult.OK; // Đóng form với trạng thái OK
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Hide();
        }
    }
}
