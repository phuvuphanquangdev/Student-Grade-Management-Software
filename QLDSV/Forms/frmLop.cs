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
    public partial class frmLop : Form
    {
        public frmLop()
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
            DGVLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.Lop";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVLop.DataSource = table;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into Lop values( '" + txtMaLop.Text + "', N'" + txtTenLop.Text + "' , N'" + txtKhoaHoc.Text + "', N'" + txtMaKhoa.Text + "')";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from Lop where MaLop = '" + txtMaLop.Text + "'";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaLop.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update Lop set TenLop = N'" + txtTenLop.Text + "', KhoaHoc = N'" + txtKhoaHoc.Text + "', MaKhoa = N'" + txtMaKhoa.Text + "' Where MaLop = '" + txtMaLop.Text + "'";
            command.ExecuteNonQuery();
            LoadLop();
        }

        private void frmLop_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadLop();
        }

        private void DGVLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVLop.CurrentRow.Index;
            txtMaLop.Text = DGVLop.Rows[i].Cells[0].Value.ToString();
            txtTenLop.Text = DGVLop.Rows[i].Cells[1].Value.ToString();
            txtKhoaHoc.Text = DGVLop.Rows[i].Cells[2].Value.ToString();
            txtMaKhoa.Text = DGVLop.Rows[i].Cells[3].Value.ToString();
        }

       
    }
}
