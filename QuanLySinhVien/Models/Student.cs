using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public double? DiemTb { get; set; }
        public int KhoaId { get; set; }
        public Khoa? Khoa { get; set; }
    }
}
