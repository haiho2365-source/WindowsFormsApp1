using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUSQLBH;
using DTOQLBH;
namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        BUSLoaiSanPham busloaisanpham = new BUSLoaiSanPham();
        BUSSanPham bUSSanPham = new BUSSanPham();
        private void Form1_Load(object sender, EventArgs e)
        {
            cbLoaiSanPham.DataSource = busloaisanpham.loadLoaiSanPham();
            cbLoaiSanPham.DisplayMember = "TenLoai";
            cbLoaiSanPham.ValueMember = "MaLoai";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            dataGridViewSanPham.DataSource = bUSSanPham.loadSanPham();
            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            txtDVT.Text = "";
            txtGia.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            DTOSanPham spMoi = new DTOSanPham();
            spMoi.MaSP = txtMaSP.Text;
            spMoi.TenSP = txtTenSP.Text;
            spMoi.DVTinh = txtDVT.Text;
            spMoi.DonGia = int.Parse(txtGia.Text);
            spMoi.MaLoai = cbLoaiSanPham.SelectedValue.ToString();

            if (!bUSSanPham.insertSanPham(spMoi) )
            {
                MessageBox.Show("khong thanh cong");
            }
        }
    }
}
