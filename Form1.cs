using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace dua1C_
{
    public partial class Form1 : Form
    {
        int opt = -1;
        CuaHangTienLoi_CircleKEntities db = new CuaHangTienLoi_CircleKEntities();

        public Form1()
        {
            InitializeComponent();
        }
        public void HoaDon()
        {
            dgHoaDon.DataSource = db.HoaDon.ToList();
      
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HoaDon();
           
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            txtMaHoaDonCT.Clear();
            txtMaKhachHang.Clear();
            txt_IDNhanVien.Clear();
            txt_IDHTTT.Clear();
            txtTrangThai.Clear();
            txtMaHoaDonCT.Focus();
            opt = 1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                int maHD = Convert.ToInt32(txtMaHoaDonCT.Text);
                var hoaDon = db.HoaDon.FirstOrDefault(h => h.MaHoaDon == maHD);

                if (hoaDon == null)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn cần sửa.");
                    return;
                }
                hoaDon.MaKhachHang = string.IsNullOrEmpty(txtMaKhachHang.Text) ? (int?)null : Convert.ToInt32(txtMaKhachHang.Text);
                hoaDon.ID_NhanVien = string.IsNullOrEmpty(txt_IDNhanVien.Text) ? (int?)null : Convert.ToInt32(txt_IDNhanVien.Text);
                hoaDon.ID_HinhThucThanhToan = string.IsNullOrEmpty(txt_IDHTTT.Text) ? (int?)null : Convert.ToInt32(txt_IDHTTT.Text);
                hoaDon.NgayBan = dtpNgayBan.Value;
                hoaDon.TrangThai = txtTrangThai.Text;

                db.SaveChanges();
                MessageBox.Show("Cập nhật hóa đơn thành công!");
                HoaDon(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa hóa đơn: " + ex.Message);
            }
        }

        private void dgHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgHoaDon.CurrentRow != null)
                {
                    int maHD = Convert.ToInt32(dgHoaDon.CurrentRow.Cells[0].Value); 

                    var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa Hóa đơn {maHD} không?",
                                                  "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        var dsCT = db.HoaDonChiTiet.Where(x => x.MaHoaDon == maHD).ToList();
                        foreach (var ct in dsCT)
                        {
                            db.HoaDonChiTiet.Remove(ct);
                        }

                       
                        var hd = db.HoaDon.FirstOrDefault(x => x.MaHoaDon == maHD);
                        if (hd != null)
                        {
                            db.HoaDon.Remove(hd);
                            db.SaveChanges();
                            MessageBox.Show("Xóa hóa đơn thành công!");

                            
                            HoaDon();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy hóa đơn.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                HoaDon hd = new HoaDon();

                if (!int.TryParse(txtMaKhachHang.Text.Trim(), out int maKH))
                {
                    MessageBox.Show("Mã khách hàng phải là số nguyên.");
                    return;
                }
                hd.MaKhachHang = maKH;

                
                if (!int.TryParse(txt_IDNhanVien.Text.Trim(), out int maNV))
                {
                    MessageBox.Show("Mã nhân viên phải là số nguyên.");
                    return;
                }
                hd.ID_NhanVien = maNV;

                
                if (!int.TryParse(txt_IDHTTT.Text.Trim(), out int maTT))
                {
                    MessageBox.Show("Mã thanh toán phải là số nguyên.");
                    return;
                }
                hd.ID_HinhThucThanhToan = maTT;

               
                hd.NgayBan = dtpNgayBan.Value;

               
                hd.TrangThai = txtTrangThai.Text.Trim();

                db.HoaDon.Add(hd);
                db.SaveChanges();

                MessageBox.Show("Thêm hóa đơn thành công!");
                HoaDon(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message);
            }
        }

        private void txtMaHoaDon_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
