namespace QLDSV.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Diem")]
    public partial class Diem
    {
        [StringLength(10)]
        public string MaSV { get; set; }

        [StringLength(10)]
        public string MaMH { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LanThi { get; set; }

        public int? HeSo { get; set; }

        [Column("Diem")]
        public double? Diem1 { get; set; }

        [StringLength(3)]
        public string TrangThai { get; set; }

        public virtual MonHoc MonHoc { get; set; }

        public virtual SinhVien SinhVien { get; set; }
    }
}
