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
        public void HienThiDuLieu()
        {
            dgHoaDon.DataSource = db.chon_HoaDon();
        }
        public void HoaDonChiTiet()
        {
            dgHDCT.DataSource = db.chon_HDCT();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
            HienThiHDCT();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            txtMaHoaDon.Clear();
            txtMaKhachHang.Clear();
            txt_IDNhanVien.Clear();
            txt_IDHTTT.Clear();
            txtTrangThai.Clear();
            txtMaHoaDon.Focus();
            opt = 1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                int? MaHoaDon = Convert.ToInt32(txtMaHoaDon.Text);
                int maKhachHang = Convert.ToInt32(txtMaKhachHang.Text);
                int idNhanVien = Convert.ToInt32(txt_IDNhanVien.Text);
                int idHTTT = Convert.ToInt32(txt_IDHTTT.Text);
                DateTime? ngayBan = dtpNgayBan.Value;
                string trangThai = txtTrangThai.Text;

                db.sua_HoaDon(MaHoaDon, maKhachHang, idNhanVien, idHTTT, ngayBan, trangThai);

                HienThiDuLieu();
                MessageBox.Show("Cập nhật hóa đơn thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                long id = Convert.ToInt64(dgHoaDon[0, dgHoaDon.CurrentRow.Index].Value);
                db.xoa_HoaDon(id);
                HienThiDuLieu();
                MessageBox.Show("Xóa dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
       
        private void btnXoaCT_Click(object sender, EventArgs e)
        {
           
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMaHDCT.Clear();
            txtSoLuong.Clear();
            txtGiaBan.Clear();
            txt_IDSanPham.Clear();
            txtMaHDCT.Focus();

        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
           
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
