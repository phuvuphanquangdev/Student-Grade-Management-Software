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
    public partial class FrmDangKy : Form
    {
        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void btnBackLG_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }

        private void btnSignUP_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True");
            try
            {
                con.Open();
                if (txtPassword.Text == txtRePassword.Text)
                {
                    string sql = "insert into DangNhap (  HoTen,Email,TenDangNhap,MatKhau ) VALUES (N'" + txtFullName.Text + "',N'" + txtEmail.Text + "',N'" + txtUserName.Text + "',N'" + txtPassword.Text + "')";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    int dta = cmd.ExecuteNonQuery();

                    if (dta == 1)
                    {
                        MessageBox.Show("Đăng Ký Thành Công! ");
                    }
                }
                else
                {
                    MessageBox.Show("Đăng Ký Thất Bại! ");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi Kết Nối! ");
            }
        }
    }
}
