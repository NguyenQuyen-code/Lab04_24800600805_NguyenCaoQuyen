using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Models
{
    public class QuanLySinhVienDbContext : DbContext
    {
        public DbSet<Student> SinhViens { get; set; } = null;
        public DbSet<Khoa> Khoa { get; set; } = null;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
