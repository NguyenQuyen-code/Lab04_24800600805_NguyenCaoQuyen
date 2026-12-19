using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Models
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
