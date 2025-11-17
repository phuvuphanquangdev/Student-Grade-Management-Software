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
    public partial class frmLichHoc : Form
    {
        public frmLichHoc()
        {
            InitializeComponent();
        }


        SqlConnection connection;
        SqlCommand command;
        string str = @"Data Source=LAPTOP-RAKLD1NN;Initial Catalog=QLDSV;Integrated Security=True";
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();
        
         

        void LoadLichHoc()
        {
            connection = new SqlConnection(str);
            connection.Open();
            DGVLICHHOC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            command = connection.CreateCommand();

                string sql = " select  MH.TenMH ,MH.PhongHoc ";
            sql += " from MonHoc as MH ";
            sql += " Inner join BatDauVaKetThuc as BDVKT on MH.MaMH = MH.MaMH ";
            sql += " inner join DangKyMonHoc as DKMH on BDVKT.ID = DKMH.ID ";
            sql += "inner join Thu as T1 on BDVKT.ID = T1.IDStartAndEnd ";
            sql += "inner join TietHoc as TH on T1.ID = TH.ThuID ";
            sql += "inner join SinhVien as SV on DKMH.MaSV = SV.MaSV ";
            sql += "where SV.MaSV = '"+txtTimKiem.Text+"' and BDVKT.NgayBatDau >= '"+ dtpStart.Value.ToString("yyyy-MM-dd") + "' and BDVKT.NgayKetThuc <= '" + dtpEnd.Value.ToString("yyyy-MM-dd") + "' ";
            command.CommandText = sql;
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            DGVLICHHOC.DataSource = table;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadLichHoc();
        }

        

        private void frmLichHoc_Load(object sender, EventArgs e)
        {
            
            
        }

       

        private void DGVLICHHOC_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
           
        }

        private void DGVLICHHOC_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
        }

       
    }
}
