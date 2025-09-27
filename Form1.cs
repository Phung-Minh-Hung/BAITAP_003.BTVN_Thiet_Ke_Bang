using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAITAP_003.BTVN
{
    public partial class FrmBai3 : Form
    {
        public FrmBai3()
        {
            InitializeComponent();
        }
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
                if (n % i == 0) return false;
            return true;
        }
        private void FrmBai3_Load(object sender, EventArgs e)
        {
            textBox1.Clear();
            cboSo.Items.Clear();
            listBox1.Items.Clear();
            textBox1.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();
            if (!int.TryParse(text, out int so) || so < 1)
            {
                MessageBox.Show("Vui lòng nhập số nguyên dương (>=1).", "Lỗi nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.SelectAll();
                textBox1.Focus();
                return;
            }
            string sSo = so.ToString();
            if (cboSo.Items.Contains(sSo))
            {
                MessageBox.Show("Số này đã tồn tại trong danh sách.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            cboSo.Items.Add(sSo);
            cboSo.SelectedItem = sSo; // chọn số vừa thêm
            textBox1.Clear();
            textBox1.Focus();
        
        }
        private void btnTong_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int tong = 0;
            foreach (var item in listBox1.Items)
                tong += int.Parse(item.ToString());

            MessageBox.Show("Tổng các ước số = " + tong, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
                Application.Exit();
        }

        private void cboSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (cboSo.SelectedItem == null) return;
            int so = int.Parse(cboSo.SelectedItem.ToString());

            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                    listBox1.Items.Add(i);
            }
        }

        private void btnChan_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int dem = 0;
            foreach (var item in listBox1.Items)
            {
                int v = int.Parse(item.ToString());
                if (v % 2 == 0) dem++;
            }

            MessageBox.Show("Số lượng ước số chẵn = " + dem, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNguyenTo_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Chưa có ước số. Vui lòng chọn số trong ComboBox.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int dem = 0;
            foreach (var item in listBox1.Items)
            {
                int v = int.Parse(item.ToString());
                if (IsPrime(v)) dem++;
            }

            MessageBox.Show("Số lượng ước số nguyên tố = " + dem, "Kết quả",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
