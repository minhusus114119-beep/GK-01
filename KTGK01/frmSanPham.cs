using KTGK01.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace De02
{
    public partial class frmSanpham : Form
    {
        private Model1 db = new Model1();
        private bool isEditing = false;
        private string editingMaSP = null;

        public frmSanpham()
        {
            InitializeComponent();
        }

        private void frmSanpham_Load(object sender, EventArgs e)
        {
            LoadLoaiSP();
            LoadSanPham();
            SetButtonState(false);
        }

        private void LoadLoaiSP()
        {
            var loaisp = db.LoaiSPs.ToList();
            cboLoaiSP.DataSource = loaisp;
            cboLoaiSP.DisplayMember = "TenLoai";
            cboLoaiSP.ValueMember = "MaLoai";
        }

        private void LoadSanPham()
        {
            lvSanpham.Items.Clear();
            var sanphams = from sp in db.Sanphams
                           join l in db.LoaiSPs on sp.MaLoai equals l.MaLoai
                           select new { sp.MaSP, sp.TenSP, sp.Ngaynhap, l.TenLoai };

            foreach (var sp in sanphams)
            {
                var item = new ListViewItem(sp.MaSP);
                item.SubItems.Add(sp.TenSP);
                item.SubItems.Add(sp.Ngaynhap.HasValue ? sp.Ngaynhap.Value.ToString("dd/MM/yyyy") : "");
                item.SubItems.Add(sp.TenLoai);
                lvSanpham.Items.Add(item);
            }
        }

        private void SetButtonState(bool isInputMode)
        {
            isEditing = isInputMode;
            btThem.Enabled = btSua.Enabled = btXoa.Enabled = btThoat.Enabled = !isInputMode;
            btLuu.Enabled = btKLuu.Enabled = isInputMode;
        }

        private void ClearInputs()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            dtNgaynhap.Value = DateTime.Now;
            if (cboLoaiSP.Items.Count > 0) cboLoaiSP.SelectedIndex = 0;
        }

        // --- Button Events ---

        private void btThem_Click(object sender, EventArgs e)
        {
            editingMaSP = null;
            ClearInputs();
            txtMaSP.Focus();
            SetButtonState(true);
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa.");
                return;
            }

            var item = lvSanpham.SelectedItems[0];
            editingMaSP = item.SubItems[0].Text;
            txtMaSP.Text = editingMaSP;
            txtTenSP.Text = item.SubItems[1].Text;
            dtNgaynhap.Value = DateTime.ParseExact(item.SubItems[2].Text, "dd/MM/yyyy", null);
            cboLoaiSP.Text = item.SubItems[3].Text;

            SetButtonState(true);
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string maSP = lvSanpham.SelectedItems[0].Text;
                var sp = db.Sanphams.Find(maSP);
                if (sp != null)
                {
                    db.Sanphams.Remove(sp);
                    db.SaveChanges();
                    LoadSanPham();
                }
            }
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text) ||
                string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (editingMaSP == null) // Thêm mới
            {
                if (db.Sanphams.Any(x => x.MaSP == txtMaSP.Text))
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại!");
                    return;
                }

                var sp = new Sanpham
                {
                    MaSP = txtMaSP.Text,
                    TenSP = txtTenSP.Text,
                    Ngaynhap = dtNgaynhap.Value,
                    MaLoai = cboLoaiSP.SelectedValue.ToString()
                };
                db.Sanphams.Add(sp);
            }
            else // Sửa
            {
                var sp = db.Sanphams.Find(editingMaSP);
                if (sp != null)
                {
                    sp.TenSP = txtTenSP.Text;
                    sp.Ngaynhap = dtNgaynhap.Value;
                    sp.MaLoai = cboLoaiSP.SelectedValue.ToString();
                }
            }

            db.SaveChanges();
            LoadSanPham();
            SetButtonState(false);
        }

        private void btKLuu_Click(object sender, EventArgs e)
        {
            SetButtonState(false);
            if (!string.IsNullOrEmpty(editingMaSP))
            {
                LoadSanPham();
            }
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            if (btLuu.Enabled)
            {
                var result = MessageBox.Show("Dữ liệu chưa lưu. Bạn có muốn thoát?", "Cảnh báo",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No) return;
            }
            this.Close();
        }

        private void lvSanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSanpham.SelectedItems.Count > 0)
            {
                var item = lvSanpham.SelectedItems[0];
                txtMaSP.Text = item.SubItems[0].Text;
                txtTenSP.Text = item.SubItems[1].Text;
                dtNgaynhap.Value = DateTime.ParseExact(item.SubItems[2].Text, "dd/MM/yyyy", null);
                cboLoaiSP.Text = item.SubItems[3].Text;
            }
        }

        private void cboLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadSanPham(txtTimKiem.Text.Trim());
        }

        private void LoadSanPham(string keyword = null)
        {
            lvSanpham.Items.Clear();

            var query = from sp in db.Sanphams
                        join l in db.LoaiSPs on sp.MaLoai equals l.MaLoai
                        select new { sp.MaSP, sp.TenSP, sp.Ngaynhap, l.TenLoai };

            // Nếu có từ khóa tìm kiếm → lọc theo TenSP (không phân biệt hoa/thường)
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.TenSP.ToLower().Contains(keyword.ToLower()));
            }

            var results = query.ToList();

            foreach (var sp in results)
            {
                var item = new ListViewItem(sp.MaSP);
                item.SubItems.Add(sp.TenSP);
                item.SubItems.Add(sp.Ngaynhap.HasValue ? sp.Ngaynhap.Value.ToString("dd/MM/yyyy") : "");
                item.SubItems.Add(sp.TenLoai);
                lvSanpham.Items.Add(item);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            LoadSanPham(keyword);
        }
    }
}