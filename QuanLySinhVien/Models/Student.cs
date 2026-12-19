
using System;
using System.ComponentModel;

namespace QuanLySinhVien.Models
{
    public class Student
    {
        // Constructor mặc định cho Entity Framework Core
        public Student()
        {
        }

        // Constructor có tham số
        public Student(int id, string maSV, string hoTen,
            DateTime ngaySinh, string gioiTinh,
            double? diemTb, int khoaId)
        {
            Id = id;
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            DiemTb = diemTb;
            KhoaId = khoaId;
        }

        public int Id { get; set; }

        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "";

        [DisplayName("Điểm TB")]
        public double? DiemTb { get; set; }

        [Browsable(false)]
        public int KhoaId { get; set; }

        public Khoa? Khoa { get; set; }
    }
}
