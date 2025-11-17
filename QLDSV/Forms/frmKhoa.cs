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
    public partial class frmKhoa : Form
    {
        public frmKhoa()
        {
            InitializeComponent();
        }

        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        void LoadKhoa()
        {
            DGVKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.Khoa";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVKhoa.DataSource = table;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into Khoa values( '" + txtMaKhoa.Text + "', N'" + txtTenKhoa.Text + "' , N'" + txtSDT.Text + "')";
            command.ExecuteNonQuery();
            LoadKhoa();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from Khoa where MaKhoa = '" + txtMaKhoa.Text + "'";
            command.ExecuteNonQuery();
            LoadKhoa();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaKhoa.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update Khoa set TenKhoa = N'" + txtTenKhoa.Text + "', SDT = N'" + txtSDT.Text + "' Where MaKhoa = '" + txtMaKhoa.Text + "'";
            command.ExecuteNonQuery();
            LoadKhoa();
        }

        private void frmKhoa_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadKhoa();
        }

        private void DGVKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVKhoa.CurrentRow.Index;
            txtMaKhoa.Text = DGVKhoa.Rows[i].Cells[0].Value.ToString();
            txtTenKhoa.Text = DGVKhoa.Rows[i].Cells[1].Value.ToString();
            txtSDT.Text = DGVKhoa.Rows[i].Cells[2].Value.ToString();
        }
    }
}
