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
using QLDSV.Models;

namespace QLDSV.Forms
{
    public partial class frmDKMonHoc : Form
    {
        public frmDKMonHoc()
        {
            InitializeComponent();
        }

        KetNoiDuLieu Context = new KetNoiDuLieu();

        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();


        void LoadDKMonHoc()
        {
            DGVDKMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.DangKyMonHoc";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVDKMonHoc.DataSource = table;
        }

        private void icoBtnAdd_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = "insert into DangKyMonHoc values( N'" + txtMaSV.Text + "', N'" + txtMaMH.Text + "' , N'" + txtHoTenSV.Text + "', N'" + txtGT.Text + "', N'" + txtNgaySinh.Text + "')";
            command.ExecuteNonQuery();
            LoadDKMonHoc();
        }

        private void frmDKMonHoc_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadDKMonHoc();
        }

        private void icoBtnEdit_Click(object sender, EventArgs e)
        {
            txtMaSV.ReadOnly = true;
            command = connection.CreateCommand();
            command.CommandText = "update DangKyMonHoc set MaSV = N'" + txtMaMH.Text + "', HoTenSV = N'" + txtHoTenSV.Text + "', GioiTinh = N'" + txtGT.Text + "', NgaySinh = N'" + txtNgaySinh.Text + "' Where MaMH = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadDKMonHoc();
        }

        private void icoBtnDelete_Click(object sender, EventArgs e)
        {
            command = connection.CreateCommand();
            command.CommandText = " delete from DangKyMonHoc where MaMH = '" + txtMaSV.Text + "'";
            command.ExecuteNonQuery();
            LoadDKMonHoc();
        }

        private void DGVDKMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = DGVDKMonHoc.CurrentRow.Index;
            txtMaSV.Text = DGVDKMonHoc.Rows[i].Cells[0].Value.ToString();
            txtMaMH.Text = DGVDKMonHoc.Rows[i].Cells[1].Value.ToString();
            txtHoTenSV.Text = DGVDKMonHoc.Rows[i].Cells[2].Value.ToString();
            txtGT.Text = DGVDKMonHoc.Rows[i].Cells[3].Value.ToString();
            txtNgaySinh.Text = DGVDKMonHoc.Rows[i].Cells[4].Value.ToString();
        }
    }
}
