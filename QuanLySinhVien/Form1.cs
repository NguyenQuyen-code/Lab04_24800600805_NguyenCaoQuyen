using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Models;

namespace QuanLySinhVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            FormThemKhoa formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var db = new QuanLySinhVienDbContext();
                    db.Khoa.Add(new Khoa { TenKhoa = formThemKhoa.TenKhoaMoi! });
                    db.SaveChanges();
                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();

                var listKhoa = db.Khoa.ToList();

                cmbKhoa.DataSource = null;
                cmbKhoa.DataSource = listKhoa;

                // Hiển thị tên khoa lên ComboBox
                cmbKhoa.DisplayMember = "TenKhoa";

                // Lưu giá trị Id của khoa được chọn
                cmbKhoa.ValueMember = "Id";

                if (cmbKhoa.Items.Count > 0)
                {
                    cmbKhoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách khoa:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }





        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens.Include(sv => sv.Khoa).ToList();
                dgvSinhVien.Rows.Clear();
                foreach (var item in listStudent)
                {
                    dgvSinhVien.Rows.Add(item.Id, item.MaSV, item.HoTen, item.NgaySinh,
       item.GioiTinh, item.Khoa.TenKhoa, item.DiemTb);

                }
                lblTongSV.Text = $"Tổng số sinh viên: {db.SinhViens.Count()}";
                lblStatus.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi kết nối CSDL";
            }
        }
        private void LamMoiForm()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rbNam.Checked = true;
            if (cmbKhoa.Items.Count > 0) cmbKhoa.SelectedIndex = 0;

            txtMSSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMSSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            double? diemTB = null;
            if (string.IsNullOrWhiteSpace(txtMSSV.Text.Trim()) ||
      string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text, out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng 0 - 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                diemTB = diem;
            }
            else
            {
                try
                {
                    using var db = new QuanLySinhVienDbContext();
                    // Kiểm tra trùng Mã SV bằng truy vấn THẬT trong database 
                    if (db.SinhViens.Any(sv => sv.MaSV == txtMSSV.Text.Trim()))
                    {
                        MessageBox.Show($"Mã SV \"{txtMSSV.Text.Trim()}\" đã tồn tại!", "Trùng dữ  liệu",

                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    db.SinhViens.Add(new Student
                    {
                        MaSV = maSV,
                        HoTen = hoTen,
                        NgaySinh = dtpNgaySinh.Value,
                        GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                        KhoaId = (cmbKhoa.SelectedItem as Khoa).Id,
                        DiemTb = diemTB
                    });
                    db.SaveChanges();   // BẮT BUỘC: chưa gọi thì chưa ghi thật xuống database 
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LamMoiForm();
                    LayDanhSachSinhVien();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private int? idDangSua = null;
        
       
       

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Student? sv = dgvSinhVien.Rows[e.RowIndex].DataBoundItem as Student;
            if (sv == null) return;
            txtMSSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cmbKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTb.HasValue ? sv.DiemTb.Value.ToString() : "";
            idDangSua = sv.Id;
            txtMSSV.Enabled = false;   // khóa Mã SV vì đây là khóa định danh, không cho đổi khi sửa
        }
    }
}
    

