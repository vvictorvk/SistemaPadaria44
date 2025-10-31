using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormsPadaria
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Olá, Parceiro");

        }

        private void btnCadUso_Click(object sender, EventArgs e)
        {

            frmCadUsuario frmCadUsuario = new frmCadUsuario();

            frmCadUsuario.Show();
            this.Hide();

            string nomeUsuario = txtNomeUsu.Text;
            string emailUsuario = txtEmailUsu.Text;
            string senhaUsuario = txtSenhaUsu.Text;

            int idPerfilAcessoUsuario = new frmCadUsuario;
        }
    }
}
