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
    public partial class frmTimKiem : Form
    {
        public frmTimKiem()
        {
            InitializeComponent();
        }

        KetNoiDuLieu Context = new KetNoiDuLieu();

        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();


        void LoadMonHoc()
        {
            DGVTimKiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.MonHoc";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            //DGVTimKiem.DataSource = table;
        }

        public SqlConnection cn = new SqlConnection();
        public void Ketnoi()
        {
            try
            {
                if (cn.State == 0)
                {
                    cn.ConnectionString = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
                    cn.Open();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable XemDL(string sql)
        {

            Ketnoi();

            SqlDataAdapter adap = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            adap.Fill(dt);

            return dt;

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = XemDL("select * from MonHoc where TenMH like N'%" + txtTimKiem.Text.Trim() + "%' ");
            DGVTimKiem.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                DGVTimKiem.Rows.Add();
                int rowidx = DGVTimKiem.Rows.Count - 1;
                DGVTimKiem.Rows[rowidx].Cells["Column1"].Value = row["MaMH"];
                DGVTimKiem.Rows[rowidx].Cells["Column2"].Value = row["TenMH"];
                DGVTimKiem.Rows[rowidx].Cells["Column3"].Value = row["SoTinChi"];
                DGVTimKiem.Rows[rowidx].Cells["Column4"].Value = row["HinhThucThi"];
                DGVTimKiem.Rows[rowidx].Cells["Column5"].Value = row["HocKy"];
                DGVTimKiem.Rows[rowidx].Cells["Column6"].Value = row["PhongHoc"];
            }
        }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(str);
            connection.Open();
            LoadMonHoc();
        }
    }
}
