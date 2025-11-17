using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLDSV.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            txtpassword.UseSystemPasswordChar = true;
            txtpassword.MaxLength = 10;
            this.Text = string.Empty;
            this.ControlBox = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {          
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True");
            try
            {
                con.Open();
                string tk = txtUserName.Text;
                string mk = txtpassword.Text;
                string sql = "select * from DangNhap where TenDangNhap= '" + tk + "' and MatKhau = '" + mk + "'";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataReader dta = cmd.ExecuteReader();

                if (dta.Read() == true)
                {

                    MessageBox.Show("Đăng Nhập Thành Công !" );
                    frmMain main = new frmMain();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Đăng Nhập Thất Bại!!");
                    txtUserName.Clear();
                    txtpassword.Clear();
                    txtUserName.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Kết Nối");
            }
        }

        private void LblClear_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtpassword.Clear();
            txtUserName.Focus();
        }

        private void LblExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có thực sự muốn thoát ?", "Thông Báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                this.Close();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtUserName.Select();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            FrmDangKy dk = new FrmDangKy();
            dk.Show();
            this.Hide();
        }
    }
}
