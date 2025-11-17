using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KimtToo.VisualReactive;
using QLDSV.Forms;

namespace QLDSV
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            customizeDesing();
        }

        private Form activeForm = null;
        // tác dụng hiện cửa sổ forms nhỏ trong forms chính
        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelChildForm.Controls.Add(childForm);
            panelChildForm.Tag = childForm;
            childForm.BringToFront();
            childForm.WindowState = FormWindowState.Maximized;
            childForm.AutoSize = true;
            childForm.AutoScaleMode = AutoScaleMode.Inherit;
            childForm.Show();
        }

        // tác dụng ẩn các panel khi mới vào giao diện Menu
        private void customizeDesing()
        {
            pnlQuanLyMenu.Visible = false;
            pnlThaoTacMenu.Visible = false;
        }

        // tác dụng làm ẩn panel menu
        private void hideSubMenu()
        {
            if (pnlQuanLyMenu.Visible == true)
                pnlQuanLyMenu.Visible = false;
            if (pnlThaoTacMenu.Visible == true)
                pnlThaoTacMenu.Visible = false;         
        }

        // tác dụng của hàm giúp show panel khi ấn vào nút chính 
        private void showSubMenu(Panel SubMenu)
        {
            if (SubMenu.Visible == false)
            {
                hideSubMenu();
                SubMenu.Visible = true;
            }
            else
                SubMenu.Visible = false;
        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlQuanLyMenu);
        }

        private void btnThaoTac_Click(object sender, EventArgs e)
        {
            showSubMenu(pnlThaoTacMenu);
        }

        private void Reset()
        {
            pnlQuanLyMenu.Visible = false;
            pnlThaoTacMenu.Visible = false;
            
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
                activeForm.Close();
            Reset();
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            openChildForm(new frmKhoa());
        }

        private void btnLop_Click(object sender, EventArgs e)
        {
            openChildForm(new frmLop());
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            openChildForm(new frmSinhVien());
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            openChildForm(new frmMonHoc());
        }

        private void btnGiangVien_Click(object sender, EventArgs e)
        {
            openChildForm(new frmGiangVien());
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            openChildForm(new frmDiem());
        }

        private void btnDTB_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            openChildForm(new frmTimKiem());
        }

        private void btnDKMH_Click(object sender, EventArgs e)
        {
            openChildForm(new frmDKMonHoc());
        }

        private void btnLichHoc_Click(object sender, EventArgs e)
        {
            openChildForm(new Form1());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            openChildForm(new frmThongKe());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có thực sự muốn thoát ?", "Thông Báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                FrmLogin dangnhap = new FrmLogin();
                dangnhap.Show();
                this.Hide();
            }
        }

        private void icoBtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void icoBtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
