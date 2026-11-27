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
using System.Xml.Serialization;
using Excel = Microsoft.Office.Interop.Excel;


namespace BuiXuanLongDeThiLTTQV1
{
    public partial class Form_NhanVien : Form
    {
        public DbConnection _db = new DbConnection();
        public string _tenAnh = "";

        public Form_NhanVien()
        {
            InitializeComponent();
        }

        private void Form_NhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            LoadPhongBan();
        }
        public void LoadData()
        {
            string sql = "select * from tblNhanVien";
            dgv_NhanVien.DataSource = _db.DataRender(sql);
        }
        public void LoadPhongBan()
        {
            string[] data = { "Kế Toán", "Thu Ngân", "Bảo vệ" };
            cbbPhongBan.DataSource = data;
            cbbPhongBan.SelectedIndex = 1;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
            if(rs == DialogResult.Yes)
            {
                Close();
            }
        }

        public void LoadAnh(string tenAnh)
        {
            if (!string.IsNullOrEmpty(tenAnh))
            {
                string path = Application.StartupPath + @"\Image\" + tenAnh.Trim();
                if (File.Exists(path))
                {
                    picAvata.ImageLocation = path;
                }
                else
                {
                    picAvata.Image = null;
                }
            }
            else
            {
                picAvata.Image = null;
            }
        }

        private void dgv_NhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgv_NhanVien.Rows[e.RowIndex];

            txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
            txtTenNV.Text = row.Cells["TenNV"].Value?.ToString();
            txtLuong.Text = row.Cells["MucLuong"].Value?.ToString();
            txtSDT.Text = row.Cells["SoDT"].Value?.ToString();

            cbbPhongBan.Text = row.Cells["PhongBan"].Value?.ToString();

            string gt = row.Cells["GioiTinh"].Value?.ToString();

            if(gt == "Nam")
            {
                rdbNam.Checked = true;
                rdbNu.Checked = false;
            }
            else if(gt == "Nữ")
            {
                rdbNam.Checked = false;
                rdbNu.Checked = true;
            }
            else
            {
                rdbNam.Checked = false;
                rdbNu.Checked = false;
            }

            string tenAnh = row.Cells["Anh"].Value?.ToString();
            LoadAnh(tenAnh);


            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThem.Enabled = false;

            _tenAnh = tenAnh ?? "";
            txtMaNV.Enabled = false;
        }

        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files| *.jpg;*.jpeg;*.png";
            dlg.Title = "Chọn Ảnh đại diện";
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                _tenAnh = Path.GetFileName(dlg.FileName);
                picAvata.ImageLocation = dlg.FileName;

                string folderImage = Path.Combine(Application.StartupPath, "Image");
                if (!Directory.Exists(folderImage))
                {
                    Directory.CreateDirectory(folderImage);

                }
                string fullPath = Path.Combine(folderImage, _tenAnh);
                if (!string.Equals(dlg.FileName, fullPath, StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(dlg.FileName, fullPath, true);
                }
            }
        }
        public void Clear()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtLuong.Clear();
            rdbNam.Checked = false;
            rdbNu.Checked = false;
            cbbPhongBan.SelectedIndex = 1;
            txtMaNV.Focus();

            picAvata.Image = null;
            _tenAnh = "";

            txtMaNV.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui Lòng nhập mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui Lòng nhập Tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui Lòng nhập SDT nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(txtLuong.Text))
            {
                MessageBox.Show("Vui Lòng nhập Lương nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuong.Focus();
                return;

            }
            if (!rdbNam.Checked && !rdbNu.Checked)
            {
                MessageBox.Show("Vui Lòng chọn giới tính nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            string maNV = txtMaNV.Text.Trim();
            string sqlCheck = $"select MaNV from tblNhanVien where MaNV = '{maNV}'";
            DataTable dtCheck = _db.DataRender(sqlCheck);

            if ( dtCheck.Rows.Count > 0 )
            {
                MessageBox.Show("MÃ nhân viên viên đã tốn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.SelectAll();
                txtMaNV.Focus();
                return;

            }
            string tenNV = txtTenNV.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string luong = txtLuong.Text.Trim();
            string gt = rdbNam.Checked ? "Nam" : "Nữ";
            string phongBan = cbbPhongBan.Text.Trim();

            string sql = $"Insert into tblNhanVien " +
                          $"Values(N'{maNV}',N'{tenNV}',N'{sdt}',N'{gt}',N'{phongBan}',N'{luong}',N'{_tenAnh}')";
            try
            {
                _db.DataChange(sql);
                MessageBox.Show("Thêm thành công");
                LoadData();
                Clear();
            }catch(Exception ex)
            {
                MessageBox.Show("Lỗi thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnResert_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui Lòng nhập Tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui Lòng nhập SDT nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;

            }
            if (string.IsNullOrWhiteSpace(txtLuong.Text))
            {
                MessageBox.Show("Vui Lòng nhập Lương nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuong.Focus();
                return;

            }
            if (!rdbNam.Checked && !rdbNu.Checked)
            {
                MessageBox.Show("Vui Lòng chọn giới tính nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }

            string maNV = txtMaNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string luong = txtLuong.Text.Trim();
            string gt = rdbNam.Checked ? "Nam" : "Nữ";
            string phongBan = cbbPhongBan.Text.Trim();

            string sql = $@"update tblNhanVien set 
                                tenNV = N'{tenNV}',
                                SoDT = N'{sdt}',
                                GioiTinh = N'{gt}',
                                PhongBan = N'{phongBan}',
                                MucLuong = N'{luong}',
                                Anh = N'{_tenAnh}'
                           Where MaNV = N'{maNV}'
                            ";

            try
            {
                _db.DataChange(sql);
                MessageBox.Show("cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadData();
                Clear();

            }catch(Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult rs = MessageBox.Show("bạn có chắc muốn xóa nhân viên!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(rs == DialogResult.Yes)
            {
                string sql = $"delete from tblNhanVien where MaNV = N'{maNV}'";
                try
                {
                    _db.DataChange(sql);
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadData();
                    Clear();
                }catch(Exception ex)
                {
                    MessageBox.Show("Lỗi xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } 
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlgSave = new SaveFileDialog();
            dlgSave.Filter = "Excel Workbook|*.xlsx" ;
            dlgSave.FileName = "DanhSach.xlsx";

            if(dlgSave.ShowDialog() == DialogResult.OK)
            {
                Excel.Application exApp = new Excel.Application();
                Excel.Workbook exBook = exApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                Excel.Worksheet exSheet = (Excel.Worksheet)exBook.Worksheets[1];

                exSheet.Range["A1:G1"].MergeCells = true;
                exSheet.Range["A1"].Value = "Danh Sách nhân viên";
                exSheet.Range["A1"].Font.Size = 16;
                exSheet.Range["A1"].Font.Bold = true;

                for (int i = 0; i < dgv_NhanVien.Columns.Count; i++)
                {
                    exSheet.Cells[3, i + 1] = dgv_NhanVien.Columns[i].HeaderText;
                    exSheet.Cells[3, i + 1].Font.Bold = true;
                }

                for (int i = 0; i < dgv_NhanVien.Rows.Count; i++)
                {
                    if (dgv_NhanVien.Rows[i].IsNewRow) continue;
                    for (int j = 0;j < dgv_NhanVien.Columns.Count; j++)
                    {
                        exSheet.Cells[i + 4, j + 1] = dgv_NhanVien.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                exSheet.Columns.AutoFit();
                exBook.SaveAs(dlgSave.FileName);
                exBook.Close();
                exApp.Quit();


                MessageBox.Show("Xuất Thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select * from tblNhanVien where MaNV is not null";
            if (txtMaNV.Text.Trim() != "")
            {
                sql += " and MaNV like '%" + txtMaNV.Text + "%'";
            }
            if(txtTenNV.Text.Trim() != "")
            {
                sql += " and TenNV like N'%" + txtTenNV.Text + "%'";
            }
            dgv_NhanVien.DataSource = _db.DataRender(sql);
        }
    }
}
