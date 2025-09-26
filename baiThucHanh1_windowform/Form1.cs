namespace baiThucHanh1_windowform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Tùy chọn: gán Accept/Cancel programmatically (nếu muốn)
            this.AcceptButton = btnDangNhap;
            this.CancelButton = btnDung;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Bạn chưa nhập Tên đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Bạn chưa nhập Mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            string thongbao = "Tên đăng nhập là: " + txtUser.Text;
            thongbao += "\r\nMật khẩu là: " + txtPass.Text;

            if (chkNho.Checked)
            {
                thongbao += "\r\nBạn có ghi nhớ.";
            }

            MessageBox.Show(thongbao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPass.Clear();
            txtUser.Focus();
            chkNho.Checked = false; // reset luôn checkbox
        }

        private void btnDung_Click(object sender, EventArgs e)
        {
            var kq = MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
