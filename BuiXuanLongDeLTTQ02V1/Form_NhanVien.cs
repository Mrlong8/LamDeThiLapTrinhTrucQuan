using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace BuiXuanLongDeLTTQ02V1
{
    public partial class Form_NhanVien : Form
    {
        DBConnection db = new DBConnection();
        public string _tenAnh = "";
        public Form_NhanVien()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn chắc chắn muốn thoát!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                Close();
            }

        }

        private void Form_NhanVien_Load(object sender, EventArgs e)
        {
            LoadDataNhanVien();
            LoadDataPhongBan();
            button2.Enabled = false;
            button3.Enabled = false;
        }
        public void LoadDataNhanVien()
        {
            string sql = "Select * from tblNhanVien";
            dgv_NhanVien.DataSource = db.DaTaRender(sql);
        }
        public void LoadDataPhongBan()
        {
            string[] dt = {"Bảo Vệ","Thu Ngân","Kế Toán" };
            comboBox1.DataSource = dt;
            comboBox1.SelectedIndex = 1;

        }

        public void LoadAnh(string tenAnh)
        {
            string path = Application.StartupPath + @"\Image\" + tenAnh.Trim();
            if (File.Exists(path))
            {
                pictureBox1.ImageLocation = path;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
        private void dgv_NhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgv_NhanVien.Rows[e.RowIndex];

            textBox1.Text = row.Cells["MaNV"].Value?.ToString();
            textBox2.Text = row.Cells["TenNV"].Value?.ToString();
            textBox3.Text = row.Cells["SoDT"].Value?.ToString();
            textBox4.Text = row.Cells["MucLuong"].Value?.ToString();

            string gt = row.Cells["GioiTinh"].Value?.ToString();
            if(gt == "Nam")
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;
            }
            else
            {
                radioButton2.Checked = true;
                radioButton1.Checked = false;
            }

            comboBox1.Text = row.Cells["PhongBan"].Value?.ToString();
            string tenANh = row.Cells["Anh"].Value?.ToString();
            LoadAnh(tenANh);
            _tenAnh = tenANh ?? "";

            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            textBox1.Enabled = false;

        }

        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dgl = new OpenFileDialog();
            if (dgl.ShowDialog() == DialogResult.OK)
            {
                _tenAnh = Path.GetFileName(dgl.FileName);
                pictureBox1.ImageLocation = dgl.FileName;

                string folderImage = Path.Combine(Application.StartupPath, "Image");
                string fullPath = Path.Combine(folderImage,_tenAnh);
                File.Copy(dgl.FileName, fullPath, true);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                 MessageBox.Show("Bạn vui lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Bạn vui lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Bạn vui lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Bạn vui lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            string sqlCheck = $"select MaNV from tblNhanVien where MaNV = '{textBox1.Text}'";
            DataTable dtCheck = db.DaTaRender(sqlCheck);

            if(dtCheck.Rows.Count > 0)
            {
                MessageBox.Show("Max bị trùng vui lòng nhập lại !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return;
            }

            string gt = radioButton1.Checked ? "Nam" : "Nữ";
            string phongBan = comboBox1.Text;
            string sql = $"Insert into tblNhanVien Values(N'{textBox1.Text}',N'{textBox2.Text}',N'{textBox3.Text}',N'{gt}',N'{phongBan}',N'{textBox4.Text}',N'{_tenAnh}')";

            try
            {
                db.DaTaChange(sql);
                MessageBox.Show("Thêm Thành công!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                LoadDataNhanVien();
                ClearData();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm thất bại !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            }

        }

        private void ClearData()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            button2.Enabled = false;
            button1.Enabled = false;
            textBox1.Enabled = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog dglSave = new SaveFileDialog();
            dglSave.FileName = "DanhSAch.xlsx";
            if (dglSave.ShowDialog() == DialogResult.OK)
            {
                Excel.Application exApp = new Excel.Application();
                Excel.Workbook exBook = exApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                Excel.Worksheet exSheet = exSheet = (Excel.Worksheet)exBook.Worksheets[1];

                exSheet.Range["A1:G1"].MergeCells = true;
                exSheet.Range["A1"].Value = "Danh Sách";
                exSheet.Range["A1"].Font.Size = 16;
                exSheet.Range["A1"].Font.Bold = true;

                for (int i = 0; i<dgv_NhanVien.Columns.Count; i++)
                {
                    exSheet.Cells[3, i + 1] = dgv_NhanVien.Columns[i].HeaderText;
                    exSheet.Cells[3,i+1].Font.Bold = true;

                }
                for (int i = 0; i < dgv_NhanVien.Rows.Count; i++)
                {
                    for (int j = 0; j < dgv_NhanVien.Columns.Count; j++)
                    {
                        exSheet.Cells[i + 4, j + 1] = dgv_NhanVien.Rows[i].Cells[j].Value?.ToString();

                    }

                }

                exSheet.Columns.AutoFit();
                exBook.SaveAs(dglSave.FileName);
                exBook.Close();
                exApp.Quit();
                MessageBox.Show("xuất thahf công !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("vui Lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return;
            }

            string gt = radioButton1.Checked ? "Nam" : "Nữ";

            string sql = $@"update tblNhanVien set 
                                TenNV = '{textBox2.Text}',
                                SoDT = '{textBox3.Text}',
                                GioiTinh = '{gt}',
                                PhongBan = '{comboBox1.Text}',
                                MucLuong = '{textBox4.Text}',
                                Anh = '{_tenAnh}'
                            Where MaNV = '{textBox1.Text}'
                            
                            ";

            try
            {
                db.DaTaChange(sql);
                MessageBox.Show("sửa thành công !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                LoadDataNhanVien();
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("sửa thất bại !", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn chắc chắn muốn xóa!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                string sql = $"Delete from tblNhanVien where MaNV = '{textBox1.Text}'";
                try
                {
                    db.DaTaChange(sql);
                    MessageBox.Show("Xóa Thành Công!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    LoadDataNhanVien();
                    ClearData();
                }
                catch(Exception ex)
                {
                    MessageBox.Show("lỗi xóa!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                }
                
            }
        }
    }
}
