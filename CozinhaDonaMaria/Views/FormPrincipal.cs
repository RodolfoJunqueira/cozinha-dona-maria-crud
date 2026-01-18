using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CozinhaDonaMaria.Views
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sairToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            sairToolStripMenuItem_Click(sender, e);
        }

        private FormCadastroIngrediente formCadastroIngrediente;

        private void cadastrarIngredienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Se o formulário já existe e não foi fechado
            if (formCadastroIngrediente != null && !formCadastroIngrediente.IsDisposed)
            {
                // Apenas traz para frente
                formCadastroIngrediente.BringToFront();
                formCadastroIngrediente.Focus();
            }
            else
            {
                // Cria uma nova instância
                formCadastroIngrediente = new FormCadastroIngrediente();
                formCadastroIngrediente.MdiParent = this; // se estiver usando MDI
                formCadastroIngrediente.Show();
            }
        }

        private void cadastrarIngredienteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            cadastrarIngredienteToolStripMenuItem_Click(sender, e);
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void sistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
