using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNS
{
    public partial class TrangChu : Form
    {
        public TrangChu()
        {
            InitializeComponent();
        }

        private void btnDanhSachNV_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }

            FormNhanVien frmNV = new FormNhanVien();

            frmNV.MdiParent = this;

            frmNV.WindowState = FormWindowState.Maximized;
            frmNV.Show();
        }

        private void TrangChu_Load(object sender, EventArgs e)
        {
            btnDanhSachNV.Text = "Danh sách\nNhân viên";
        }
    }
}
