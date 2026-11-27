using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BuiXuanLongDeThiLTTQV1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void NhanVienToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_NhanVien frm = new Form_NhanVien();
            frm.ShowDialog();
        }
    }
}
