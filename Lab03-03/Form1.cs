using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab03_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeDataGridView();
        }
        private void InitializeDataGridView()
        {
            // Tạo columns nếu chưa có
            if (dgvSV.Columns.Count == 0)
            {
                dgvSV.Columns.Add("colSTT", "STT");
                dgvSV.Columns.Add("colID", "Mã SV");
                dgvSV.Columns.Add("colName", "Họ Tên");
                dgvSV.Columns.Add("colKhoa", "Khoa");
                dgvSV.Columns.Add("colDiemTB", "Điểm TB");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Themsv themsv = new Themsv();

            if (themsv.ShowDialog() == DialogResult.OK)
            {
                // Lấy dữ liệu từ properties của Form2
                InsertUpdate(themsv.MSSV, themsv.StudentName, themsv.DiemTB, themsv.Khoa);
            }
        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Themsv themsv = new Themsv();

            if (themsv.ShowDialog() == DialogResult.OK)
            {
                InsertUpdate(themsv.MSSV, themsv.StudentName, themsv.DiemTB, themsv.Khoa);
            }
        }

        private void InsertUpdate(string id, string name,string diemtb, string khoa )
        {
            int selectedRow = dgvSV.Rows.Add();
            dgvSV.Rows[selectedRow].Cells[0].Value = selectedRow+1;
            dgvSV.Rows[selectedRow].Cells[1].Value = id;
            dgvSV.Rows[selectedRow].Cells[2].Value = name;
            dgvSV.Rows[selectedRow].Cells[3].Value = khoa;
            dgvSV.Rows[selectedRow].Cells[4].Value = diemtb;
        }
        public Form1(string id, string name, string diemtb, string khoa)
        {
            InsertUpdate(id, name, diemtb, khoa);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtTimKiem.Text.Trim().ToLower();

            // Nếu ô tìm kiếm trống, hiển thị tất cả
            if (string.IsNullOrEmpty(searchText))
            {
                foreach (DataGridViewRow row in dgvSV.Rows)
                {
                    row.Visible = true;
                }
                return;
            }

            // Tìm kiếm và ẩn các dòng không khớp
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (!row.IsNewRow && row.Cells[2].Value != null) // Cells[2] là cột tên
                {
                    string cellValue = row.Cells[2].Value.ToString().ToLower();
                    row.Visible = cellValue.Contains(searchText);
                }
            }
        }
    }
}
