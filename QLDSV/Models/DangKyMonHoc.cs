namespace QLDSV.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DangKyMonHoc")]
    public partial class DangKyMonHoc
    {
        [StringLength(10)]
        public string MaSV { get; set; }

        [StringLength(10)]
        public string MaMH { get; set; }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string HoTenSV { get; set; }

        [StringLength(3)]
        public string GioiTinh { get; set; }

        public DateTime? NgaySinh { get; set; }

        [Key]
        [Column(Order = 1)]
        public long ID { get; set; }

        public virtual BatDauVaKetThuc BatDauVaKetThuc { get; set; }

        public virtual SinhVien SinhVien { get; set; }
    }
}
