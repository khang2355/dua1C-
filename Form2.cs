using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dua1C_
{
   

    public partial class Form2 : Form
    {
        
        CuaHangTienLoi_CircleKEntities db = new CuaHangTienLoi_CircleKEntities();
        public Form2()
        {
            InitializeComponent();
        }

        private void HDCT()
        {
            try
            {
                dgHDCT.DataSource = db.HoaDonChiTiet.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu HDCT: " + ex.Message);
            }
        }

     
        private void btnThemCT_Click(object sender, EventArgs e)
        {
            try
            {
               
     
                if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
                    string.IsNullOrWhiteSpace(txt_IDSanPham.Text) ||
                    string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                    string.IsNullOrWhiteSpace(txtGiaBan.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

              
                int maHD = int.Parse(txtMaHDCT.Text.Trim());
                int idSP = int.Parse(txt_IDSanPham.Text.Trim());
                int soLuong = int.Parse(txtSoLuong.Text.Trim());
                decimal giaBan = decimal.Parse(txtGiaBan.Text.Trim());

                var tonTai = db.HoaDonChiTiet
            .FirstOrDefault(x => x.MaHoaDon == maHD && x.ID_SanPhamChiTiet == idSP);

                if (tonTai != null)
                {
                    MessageBox.Show("Chi tiết hóa đơn này đã tồn tại!");
                    return;
                }

                HoaDonChiTiet hdct = new HoaDonChiTiet
                {
                    MaHoaDon = maHD,
                    ID_SanPhamChiTiet = idSP,
                    SoLuong = soLuong,
                    GiaBan = giaBan
                };

                db.HoaDonChiTiet.Add(hdct);
                db.SaveChanges();

                HDCT(); 

                MessageBox.Show("Thêm hóa đơn chi tiết thành công!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Số lượng và giá bán phải là số!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm HDCT: " + ex.Message);
            }
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMaHDCT.Clear();
            txtSoLuong.Clear();
            txtGiaBan.Clear();
            txt_IDSanPham.Clear();
            txtMaHDCT.Focus();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            HDCT();
        }

        private void btnSuaCT_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
                    string.IsNullOrWhiteSpace(txt_IDSanPham.Text))
                {
                    MessageBox.Show("Vui lòng chọn HĐCT cần sửa từ bảng.");
                    return;
                }

              
                int maHD = int.Parse(txtMaHDCT.Text.Trim());
                int idSP = int.Parse(txt_IDSanPham.Text.Trim());
                int soLuong = int.Parse(txtSoLuong.Text.Trim());
                decimal giaBan = decimal.Parse(txtGiaBan.Text.Trim());

                
                HoaDonChiTiet hdct = db.HoaDonChiTiet.FirstOrDefault(
                    h => h.MaHoaDon == maHD && h.ID_SanPhamChiTiet == idSP);

                if (hdct != null)
                {
                    
                    hdct.SoLuong = soLuong;
                    hdct.GiaBan = giaBan;

                    db.SaveChanges();
                    HDCT(); 

                    MessageBox.Show("Sửa thành công!");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn chi tiết cần sửa.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Số lượng và giá bán phải là số.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }
        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHDCT.Text) ||
                    string.IsNullOrWhiteSpace(txt_IDSanPham.Text))
                {
                    MessageBox.Show("Vui lòng chọn dòng cần xóa từ bảng.");
                    return;
                }
                int maHD = int.Parse(txtMaHDCT.Text.Trim());
                int idSP = int.Parse(txt_IDSanPham.Text.Trim());

                var hdct = db.HoaDonChiTiet.FirstOrDefault(h => h.MaHoaDon == maHD && h.ID_SanPhamChiTiet == idSP);

                if (hdct != null)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        db.HoaDonChiTiet.Remove(hdct);
                        db.SaveChanges();
                        HDCT();
                        MessageBox.Show("Xóa thành công!");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn chi tiết để xóa.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Dữ liệu không hợp lệ.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void dgHDCT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgHDCT.Rows[e.RowIndex];

                txtMaHDCT.Text = row.Cells["MaHoaDon"].Value.ToString();
                txt_IDSanPham.Text = row.Cells["ID_SanPhamChiTiet"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGiaBan.Text = row.Cells["GiaBan"].Value.ToString();
            }
        }

        private void txtMaHDCT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
