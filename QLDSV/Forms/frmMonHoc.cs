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
    public partial class frmMonHoc : Form
    {
        public frmMonHoc()
        {
            InitializeComponent();
        }

        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();


        void LoadMonHoc()
        {
            DGVMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.MonHoc";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVMonHoc.DataSource = table;
        }
        private void icoBtnAdd_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into MonHoc values( '" + txt_MaMH.Text + "', N'" + txtTenMH.Text + "' , N'" + txtSoTC.Text + "',N'" + txtHinhThucThi.Text + "', N'" + txtHocKy.Text + "', N'" + txtPhongHoc.Text + "')";
            command.ExecuteNonQuery();
            LoadMonHoc();
        }

        private void icoBtnEdit_Click(object sender, EventArgs e)
        {
            txt_MaMH.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update MonHoc  set TenMH = N'" + txtTenMH.Text + "', SoTinChi = N'" + txtSoTC.Text + "', HinhThucThi = N'" + txtHinhThucThi.Text + "', HocKy = N'" + txtHocKy.Text + "', PhongHoc = N'" + txtPhongHoc.Text + "' Where MaMH = '" + txt_MaMH.Text + "'";
            command.ExecuteNonQuery();
            LoadMonHoc();
        }

        private void icoBtnDelete_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from MonHoc where MaMH = '" + txt_MaMH.Text + "'";
            command.ExecuteNonQuery();
            LoadMonHoc();
        }

        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadMonHoc();
        }

        private void DGVMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVMonHoc.CurrentRow.Index;
            txt_MaMH.Text = DGVMonHoc.Rows[i].Cells[0].Value.ToString();
            txtTenMH.Text = DGVMonHoc.Rows[i].Cells[1].Value.ToString();
            txtSoTC.Text = DGVMonHoc.Rows[i].Cells[2].Value.ToString();
            txtHinhThucThi.Text = DGVMonHoc.Rows[i].Cells[3].Value.ToString();
            txtHocKy.Text = DGVMonHoc.Rows[i].Cells[4].Value.ToString();
            txtPhongHoc.Text = DGVMonHoc.Rows[i].Cells[5].Value.ToString();
        }
    }
}
