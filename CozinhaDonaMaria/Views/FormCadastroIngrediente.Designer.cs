namespace CozinhaDonaMaria
{
    partial class FormCadastroIngrediente
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBoxCodigoIngrediente = new TextBox();
            textBoxNomeIngrediente = new TextBox();
            textBoxDescricaoIngrediente = new TextBox();
            BtnSalvar = new Button();
            BtnLimpar = new Button();
            dataGridViewCadastroIngrediente = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nome = new DataGridViewTextBoxColumn();
            Descricao = new DataGridViewTextBoxColumn();
            BtnAlterar = new DataGridViewButtonColumn();
            BtnExcluir = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCadastroIngrediente).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 1;
            label2.Text = "Descrição";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(143, 9);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 2;
            label3.Text = "Nome";
            // 
            // textBoxCodigoIngrediente
            // 
            textBoxCodigoIngrediente.Location = new Point(12, 32);
            textBoxCodigoIngrediente.Name = "textBoxCodigoIngrediente";
            textBoxCodigoIngrediente.Size = new Size(125, 27);
            textBoxCodigoIngrediente.TabIndex = 3;
            // 
            // textBoxNomeIngrediente
            // 
            textBoxNomeIngrediente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxNomeIngrediente.Location = new Point(143, 32);
            textBoxNomeIngrediente.Name = "textBoxNomeIngrediente";
            textBoxNomeIngrediente.Size = new Size(645, 27);
            textBoxNomeIngrediente.TabIndex = 4;
            // 
            // textBoxDescricaoIngrediente
            // 
            textBoxDescricaoIngrediente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDescricaoIngrediente.Location = new Point(12, 85);
            textBoxDescricaoIngrediente.Multiline = true;
            textBoxDescricaoIngrediente.Name = "textBoxDescricaoIngrediente";
            textBoxDescricaoIngrediente.ScrollBars = ScrollBars.Vertical;
            textBoxDescricaoIngrediente.Size = new Size(776, 103);
            textBoxDescricaoIngrediente.TabIndex = 5;
            // 
            // BtnSalvar
            // 
            BtnSalvar.Location = new Point(288, 194);
            BtnSalvar.Name = "BtnSalvar";
            BtnSalvar.Size = new Size(94, 29);
            BtnSalvar.TabIndex = 6;
            BtnSalvar.Text = "Salvar";
            BtnSalvar.UseVisualStyleBackColor = true;
            BtnSalvar.Click += BtnSalvar_Click_1;
            // 
            // BtnLimpar
            // 
            BtnLimpar.Location = new Point(429, 194);
            BtnLimpar.Name = "BtnLimpar";
            BtnLimpar.Size = new Size(94, 29);
            BtnLimpar.TabIndex = 7;
            BtnLimpar.Text = "Limpar";
            BtnLimpar.UseVisualStyleBackColor = true;
            BtnLimpar.Click += BtnLimpar_Click_1;
            // 
            // dataGridViewCadastroIngrediente
            // 
            dataGridViewCadastroIngrediente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCadastroIngrediente.Columns.AddRange(new DataGridViewColumn[] { Id, Nome, Descricao, BtnAlterar, BtnExcluir });
            dataGridViewCadastroIngrediente.Location = new Point(12, 229);
            dataGridViewCadastroIngrediente.Name = "dataGridViewCadastroIngrediente";
            dataGridViewCadastroIngrediente.RowHeadersWidth = 51;
            dataGridViewCadastroIngrediente.Size = new Size(776, 209);
            dataGridViewCadastroIngrediente.TabIndex = 8;
            dataGridViewCadastroIngrediente.CellClick += dataGridViewCadastroIngrediente_CellClick;
            dataGridViewCadastroIngrediente.CellContentClick += dataGridViewCadastroIngrediente_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Código";
            Id.MinimumWidth = 6;
            Id.Name = "Id";
            Id.Width = 125;
            // 
            // Nome
            // 
            Nome.DataPropertyName = "Nome";
            Nome.HeaderText = "Nome";
            Nome.MinimumWidth = 6;
            Nome.Name = "Nome";
            Nome.Width = 125;
            // 
            // Descricao
            // 
            Descricao.DataPropertyName = "Descricao";
            Descricao.HeaderText = "Descrição";
            Descricao.MinimumWidth = 6;
            Descricao.Name = "Descricao";
            Descricao.Width = 125;
            // 
            // BtnAlterar
            // 
            BtnAlterar.DataPropertyName = "Alterar";
            BtnAlterar.HeaderText = "Alterar";
            BtnAlterar.MinimumWidth = 6;
            BtnAlterar.Name = "BtnAlterar";
            BtnAlterar.Width = 125;
            // 
            // BtnExcluir
            // 
            BtnExcluir.DataPropertyName = "Excluir";
            BtnExcluir.HeaderText = "Excluir";
            BtnExcluir.MinimumWidth = 6;
            BtnExcluir.Name = "BtnExcluir";
            BtnExcluir.Width = 125;
            // 
            // FormCadastroIngrediente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewCadastroIngrediente);
            Controls.Add(BtnLimpar);
            Controls.Add(BtnSalvar);
            Controls.Add(textBoxDescricaoIngrediente);
            Controls.Add(textBoxNomeIngrediente);
            Controls.Add(textBoxCodigoIngrediente);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCadastroIngrediente";
            Text = "Cadastro de Ingrediente";
            Load += FormCadastroIngrediente_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCadastroIngrediente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBoxCodigoIngrediente;
        private TextBox textBoxNomeIngrediente;
        private TextBox textBoxDescricaoIngrediente;
        private Button BtnSalvar;
        private Button BtnLimpar;
        private DataGridView dataGridViewCadastroIngrediente;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Descricao;
        private DataGridViewButtonColumn BtnAlterar;
        private DataGridViewButtonColumn BtnExcluir;
    }
}
