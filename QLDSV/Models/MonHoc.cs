namespace QLDSV.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonHoc")]
    public partial class MonHoc
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MonHoc()
        {
            BatDauVaKetThucs = new HashSet<BatDauVaKetThuc>();
            GiangViens = new HashSet<GiangVien>();
            Diems = new HashSet<Diem>();
        }

        [Key]
        [StringLength(10)]
        public string MaMH { get; set; }

        [Required]
        [StringLength(50)]
        public string TenMH { get; set; }

        public int SoTinChi { get; set; }

        [StringLength(20)]
        public string HinhThucThi { get; set; }

        public int? HocKy { get; set; }

        [Required]
        [StringLength(10)]
        public string PhongHoc { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BatDauVaKetThuc> BatDauVaKetThucs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<GiangVien> GiangViens { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Diem> Diems { get; set; }
    }
}
