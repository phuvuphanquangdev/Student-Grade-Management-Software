using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LiveCharts;

namespace QLDSV.Forms
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }

 
        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        public SqlConnection cn = new SqlConnection();

        void LoadMonHoc()
        {
            connection = new SqlConnection(str);
            connection.Open();
            command = connection.CreateCommand();
            command.CommandText = "select * from DBO.MonHoc";
           
        }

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

        

        private void icbtnThucThi_Click(object sender, EventArgs e)
        {
           
            String sss = cmbMonHoc.SelectedValue.ToString();
            string sql = "SELECT Diem, COUNT(MaSV) as SV ";
            sql += " FROM dbo.Diem";
            sql += " WHERE MaMH = '" + sss.Trim() + "'";
            sql += " GROUP BY Diem ";

            DataTable dt2 = new DataTable();
            dt2 = LoadDB(sql);

            sql = "select count(MaSV) as SV from dbo.Diem";
            DataTable dt3 = LoadDB(sql);
            chartScore.Titles.Clear();
            chartScore.DataSource = dt2;

            //chartScore.Series["Score"].LabelFormat = "P0";
            chartScore.Series["Score"].XValueMember = "Diem";
            chartScore.Series["Score"].YValueMembers = "SV";
            //lblBieuDo.Text = cmbMonHoc.Text;
            //lblScore.Visible = true;
            //Chuyển kiểu biểu đồ hình tròn
            chartScore.Series[0].ChartType = SeriesChartType.Pie;
            return;
        }

        public DataTable LoadDB(string sql)
        {
            Ketnoi();
            SqlDataAdapter adap = new SqlDataAdapter(sql, cn);
            DataTable dt = new DataTable();
            adap.Fill(dt);
            return dt;
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            string sql= "select * from DBO.MonHoc";
            DataTable dt = LoadDB(sql);
            cmbMonHoc.DisplayMember = "TenMH";
            cmbMonHoc.ValueMember = "MaMH";
            cmbMonHoc.DataSource = dt;
        }
    }
}
