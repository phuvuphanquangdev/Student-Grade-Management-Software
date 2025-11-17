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
    public partial class frmGiangVien : Form
    {
        public frmGiangVien()
        {
            InitializeComponent();
        }


        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        void LoadGiangVien()
        {
            DGVGiangVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.GiangVien";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVGiangVien.DataSource = table;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into GiangVien values( '" + txtMaGV.Text + "', N'" + txtHoTenGV.Text + "' , N'" + txtGioiTinh.Text + "',N'" + txtNgaySinh.Text + "', N'" + txtDiaChi.Text + "', N'" + txtEmail.Text + "', N'" + txtSDT.Text + "', N'" + txtMaMH.Text + "')";
            command.ExecuteNonQuery();
            LoadGiangVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from GiangVien where MaGV = '" + txtMaGV.Text + "'";
            command.ExecuteNonQuery();
            LoadGiangVien();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaGV.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update GiangVien  set HotenGV = N'" + txtHoTenGV.Text + "', GioiTinh = N'" + txtGioiTinh.Text + "', NgaySinh = N'" + txtNgaySinh.Text + "', DiaChi = N'" + txtDiaChi.Text + "', Email = N'" + txtEmail.Text + "', SDT = N'" + txtSDT.Text + "', MaMH = N'" + txtMaMH.Text + "' Where MaGV = '" + txtMaGV.Text + "'";
            command.ExecuteNonQuery();
            LoadGiangVien();
        }

        private void frmGiangVien_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadGiangVien();
        }

        private void DGVGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVGiangVien.CurrentRow.Index;
            txtMaGV.Text = DGVGiangVien.Rows[i].Cells[0].Value.ToString();
            txtHoTenGV.Text = DGVGiangVien.Rows[i].Cells[1].Value.ToString();
            txtGioiTinh.Text = DGVGiangVien.Rows[i].Cells[2].Value.ToString();
            txtNgaySinh.Text = DGVGiangVien.Rows[i].Cells[3].Value.ToString();
            txtDiaChi.Text = DGVGiangVien.Rows[i].Cells[4].Value.ToString();
            txtEmail.Text = DGVGiangVien.Rows[i].Cells[5].Value.ToString();
            txtSDT.Text = DGVGiangVien.Rows[i].Cells[6].Value.ToString();
            txtMaMH.Text = DGVGiangVien.Rows[i].Cells[7].Value.ToString();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
