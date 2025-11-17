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
    public partial class frmSinhVien : Form
    {
        public frmSinhVien()
        {
            InitializeComponent();
        }


        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        void LoadLop()
        {
            DGVSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.SinhVien";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVSinhVien.DataSource = table;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into SinhVien values( '" + txtMaSV.Text + "', N'" + txtHoTenSV.Text + "' , N'" + txtHeDT.Text + "', N'" + txtGT.Text + "', N'" + txtNgaySinh.Text + "', N'" + txtDiaChi.Text + "', N'" + txtSDT.Text + "', N'" + txtMaLop.Text + "')";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from SinhVien where MaSV = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaSV.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update SinhVien set HoTenSV = N'" + txtHoTenSV.Text + "', HeDaoTao = N'" + txtHeDT.Text + "', GioiTinh = N'" + txtGT.Text + "', NgaySinh = N'" + txtNgaySinh.Text + "', DiaChi = N'" + txtDiaChi.Text + "' Where MaSV = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void frmSinhVien_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadLop();
        }

        private void DGVSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVSinhVien.CurrentRow.Index;
            txtMaSV.Text = DGVSinhVien.Rows[i].Cells[0].Value.ToString();
            txtHoTenSV.Text = DGVSinhVien.Rows[i].Cells[1].Value.ToString();
            txtHeDT.Text = DGVSinhVien.Rows[i].Cells[2].Value.ToString();
            txtGT.Text = DGVSinhVien.Rows[i].Cells[3].Value.ToString();
            txtNgaySinh.Text = DGVSinhVien.Rows[i].Cells[4].Value.ToString();
            txtDiaChi.Text = DGVSinhVien.Rows[i].Cells[5].Value.ToString();
            txtSDT.Text = DGVSinhVien.Rows[i].Cells[6].Value.ToString();
            txtMaLop.Text = DGVSinhVien.Rows[i].Cells[7].Value.ToString();
        }
    }
}
