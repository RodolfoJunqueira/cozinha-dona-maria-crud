using CozinhaDonaMaria.Controller;
using CozinhaDonaMaria.Model;
using System;
using System.Windows.Forms;

namespace CozinhaDonaMaria
{
    public partial class FormCadastroIngrediente : Form
    {
        private readonly CIngrediente _Control;

        public FormCadastroIngrediente()
        {
            _Control = new CIngrediente();
            InitializeComponent();
        }

        private bool VerificaControles()
        {
            if (textBoxNomeIngrediente.Text.Trim() == "")
            {
                MessageBox.Show("Preencha o campo nome", "Cadastro de Ingredientes", MessageBoxButtons.OK);
                textBoxNomeIngrediente.Focus();
                return false;
            }
            return true;
        }

        private void LimpaControles()
        {
            textBoxCodigoIngrediente.Clear();
            textBoxNomeIngrediente.Clear();
            textBoxDescricaoIngrediente.Clear();
            textBoxNomeIngrediente.Focus();
        }

        private void FormCadastroIngrediente_Load(object sender, EventArgs e)
        {
            CarregaGrid();
        }

        private void BtnLimpar_Click_1(object sender, EventArgs e)
        {
            LimpaControles();
        }

        private void BtnSalvar_Click_1(object sender, EventArgs e)
        {
            if (!VerificaControles())
                return;

            try
            {
                if (textBoxCodigoIngrediente.Text == "") // Incluir
                {
                    Ingrediente oIngrediente = new Ingrediente
                    {
                        Nome = textBoxNomeIngrediente.Text.Trim(),
                        Descricao = textBoxDescricaoIngrediente.Text.Trim()
                    };

                    oIngrediente = _Control.Incluir(oIngrediente);

                    textBoxCodigoIngrediente.Text = oIngrediente.Id.ToString();
                    MessageBox.Show("Registro incluído com sucesso.", "Cadastro de Ingredientes");
                }
                else // Alterar
                {
                    Ingrediente? oIngrediente = _Control.Selecionar(int.Parse(textBoxCodigoIngrediente.Text));

                    if (oIngrediente != null)
                    {
                        oIngrediente.Nome = textBoxNomeIngrediente.Text.Trim();
                        oIngrediente.Descricao = textBoxDescricaoIngrediente.Text.Trim();

                        _Control.Alterar(oIngrediente);
                        MessageBox.Show("Registro alterado com sucesso.", "Cadastro de Ingredientes");
                    }
                    else
                    {
                        MessageBox.Show("O registro selecionado para alterar não existe mais no banco de dados.", "Cadastro de Ingredientes");
                        LimpaControles();
                    }
                }

                CarregaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar os dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregaGrid()
        {
            try
            {
                dataGridViewCadastroIngrediente.AutoGenerateColumns = false;
                dataGridViewCadastroIngrediente.DataSource = _Control.SelecionarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreencheCampos(Ingrediente ing)
        {
            textBoxCodigoIngrediente.Text = ing.Id.ToString();
            textBoxNomeIngrediente.Text = ing.Nome;
            textBoxDescricaoIngrediente.Text = ing.Descricao;
            textBoxNomeIngrediente.Focus();
        }

        private void dataGridViewCadastroIngrediente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return; // clique no header

            var item = dataGridViewCadastroIngrediente.Rows[e.RowIndex].DataBoundItem as Ingrediente;
            if (item == null)
                return;

            string coluna = dataGridViewCadastroIngrediente.Columns[e.ColumnIndex].Name;

            if (coluna == "BtnAlterar")
            {
                PreencheCampos(item);
            }
            else if (coluna == "BtnExcluir")
            {
                if (MessageBox.Show("Deseja realmente excluir?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        _Control.Excluir(item.Id);
                        CarregaGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridViewCadastroIngrediente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return; // evita erro no header

            var item = dataGridViewCadastroIngrediente.Rows[e.RowIndex].DataBoundItem as Ingrediente;
            if (item == null)
                return;

            string coluna = dataGridViewCadastroIngrediente.Columns[e.ColumnIndex].Name;

            if (coluna == "BtnAlterar")
            {
                PreencheCampos(item);
            }
            else if (coluna == "BtnExcluir")
            {
                if (MessageBox.Show("Deseja realmente excluir?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        _Control.Excluir(item.Id);
                        CarregaGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
