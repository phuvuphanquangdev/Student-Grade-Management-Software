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
    public partial class frmDiem : Form
    {
        public frmDiem()
        {
            InitializeComponent();
        }
        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        void LoadDiem()
        {
            DGVDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.Diem";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVDiem.DataSource = table;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into Diem values( '" + txtMaSV.Text + "', N'" + txtMaMH.Text + "' , N'" + txtLanThi.Text + "',N'" + txtHeSo.Text + "', N'" + txtDiem.Text + "', N'" + txtTrangThai.Text + "')";
            command.ExecuteNonQuery();
            LoadDiem();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from Diem where MaSV = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadDiem();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaSV.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update Diem  set MaMH = N'" + txtMaMH.Text + "', LanThi = N'" + txtLanThi.Text + "', HeSo = N'" + txtHeSo.Text + "', Diem = N'" + txtDiem.Text + "', TrangThai = N'" + txtTrangThai.Text + "' Where MaSV = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadDiem();
        }

        private void frmDiem_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadDiem();
        }

        private void DGVDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVDiem.CurrentRow.Index;
            txtMaSV.Text = DGVDiem.Rows[i].Cells[0].Value.ToString();
            txtMaMH.Text = DGVDiem.Rows[i].Cells[1].Value.ToString();
            txtLanThi.Text = DGVDiem.Rows[i].Cells[2].Value.ToString();
            txtHeSo.Text = DGVDiem.Rows[i].Cells[3].Value.ToString();
            txtDiem.Text = DGVDiem.Rows[i].Cells[4].Value.ToString();
            txtTrangThai.Text = DGVDiem.Rows[i].Cells[5].Value.ToString();
        }
    }
}
