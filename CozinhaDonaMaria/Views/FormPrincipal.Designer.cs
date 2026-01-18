namespace CozinhaDonaMaria.Views
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripFormPrincipal = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            cadastrarIngredienteToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            sairToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStripFormPrincipal = new ContextMenuStrip(components);
            cadastrarIngredienteToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            sairToolStripMenuItem1 = new ToolStripMenuItem();
            menuStripFormPrincipal.SuspendLayout();
            contextMenuStripFormPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripFormPrincipal
            // 
            menuStripFormPrincipal.ImageScalingSize = new Size(20, 20);
            menuStripFormPrincipal.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem });
            menuStripFormPrincipal.Location = new Point(0, 0);
            menuStripFormPrincipal.Name = "menuStripFormPrincipal";
            menuStripFormPrincipal.Size = new Size(800, 28);
            menuStripFormPrincipal.TabIndex = 1;
            menuStripFormPrincipal.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cadastrarIngredienteToolStripMenuItem, toolStripMenuItem1, sairToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(75, 24);
            sistemaToolStripMenuItem.Text = "Sistema";
            sistemaToolStripMenuItem.Click += sistemaToolStripMenuItem_Click;
            // 
            // cadastrarIngredienteToolStripMenuItem
            // 
            cadastrarIngredienteToolStripMenuItem.Name = "cadastrarIngredienteToolStripMenuItem";
            cadastrarIngredienteToolStripMenuItem.Size = new Size(235, 26);
            cadastrarIngredienteToolStripMenuItem.Text = "Cadastrar Ingrediente";
            cadastrarIngredienteToolStripMenuItem.Click += cadastrarIngredienteToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(232, 6);
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(235, 26);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // contextMenuStripFormPrincipal
            // 
            contextMenuStripFormPrincipal.ImageScalingSize = new Size(20, 20);
            contextMenuStripFormPrincipal.Items.AddRange(new ToolStripItem[] { cadastrarIngredienteToolStripMenuItem1, toolStripMenuItem2, sairToolStripMenuItem1 });
            contextMenuStripFormPrincipal.Name = "contextMenuStripFormPrincipal";
            contextMenuStripFormPrincipal.Size = new Size(222, 58);
            // 
            // cadastrarIngredienteToolStripMenuItem1
            // 
            cadastrarIngredienteToolStripMenuItem1.Name = "cadastrarIngredienteToolStripMenuItem1";
            cadastrarIngredienteToolStripMenuItem1.Size = new Size(221, 24);
            cadastrarIngredienteToolStripMenuItem1.Text = "Cadastrar Ingrediente";
            cadastrarIngredienteToolStripMenuItem1.Click += cadastrarIngredienteToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(218, 6);
            // 
            // sairToolStripMenuItem1
            // 
            sairToolStripMenuItem1.Name = "sairToolStripMenuItem1";
            sairToolStripMenuItem1.Size = new Size(221, 24);
            sairToolStripMenuItem1.Text = "Sair";
            sairToolStripMenuItem1.Click += sairToolStripMenuItem1_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ContextMenuStrip = contextMenuStripFormPrincipal;
            Controls.Add(menuStripFormPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = menuStripFormPrincipal;
            Name = "FormPrincipal";
            Text = "Formulário Principal";
            WindowState = FormWindowState.Maximized;
            Load += FormPrincipal_Load;
            menuStripFormPrincipal.ResumeLayout(false);
            menuStripFormPrincipal.PerformLayout();
            contextMenuStripFormPrincipal.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripFormPrincipal;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem cadastrarIngredienteToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ContextMenuStrip contextMenuStripFormPrincipal;
        private ToolStripMenuItem cadastrarIngredienteToolStripMenuItem1;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem sairToolStripMenuItem1;
    }
}