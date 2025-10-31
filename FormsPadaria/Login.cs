using System.Net.Mail;

namespace FormsPadaria
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent(GetPictureBox1());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string emailLogin = txtUser.Text;
            string senhaLogin = txtSenha.Text;

            if (string.IsNullOrEmpty(emailLogin))
            {
                txtUser.BackColor = SystemColors.Control;

                MessageBox.Show(" O-email é obrigatorio erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                
                txtUser.Focus();

                   

            }

        }
    }
}
