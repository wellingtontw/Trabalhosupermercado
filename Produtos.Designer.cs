namespace Sistema_Supermercado
{
    partial class Produtos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Produtos));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtCodigo = new TextBox();
            txtNome = new TextBox();
            txtQuantidade = new TextBox();
            txtPreco = new TextBox();
            cbCategoria = new ComboBox();
            btnCadastrar = new Button();
            btnAtualizar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            dgvProdutos = new DataGridView();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 18);
            label1.Name = "label1";
            label1.Size = new Size(173, 21);
            label1.TabIndex = 0;
            label1.Text = "Cadastro de Produtos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(182, 57);
            label2.Name = "label2";
            label2.Size = new Size(374, 20);
            label2.TabIndex = 1;
            label2.Text = "Cadastre, edite ou remova produtos do seu estoque ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 98);
            label3.Name = "label3";
            label3.Size = new Size(126, 17);
            label3.TabIndex = 2;
            label3.Text = "Código do Produto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(33, 137);
            label4.Name = "label4";
            label4.Size = new Size(119, 17);
            label4.TabIndex = 3;
            label4.Text = "Nome do Produto";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(33, 170);
            label5.Name = "label5";
            label5.Size = new Size(67, 17);
            label5.TabIndex = 4;
            label5.Text = "Categoria";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(33, 209);
            label6.Name = "label6";
            label6.Size = new Size(156, 17);
            label6.TabIndex = 5;
            label6.Text = "Quantidade em Estoque";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(33, 243);
            label7.Name = "label7";
            label7.Size = new Size(71, 17);
            label7.TabIndex = 6;
            label7.Text = "Preço (R$)";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(182, 97);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(170, 23);
            txtCodigo.TabIndex = 7;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(182, 137);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(170, 23);
            txtNome.TabIndex = 8;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(197, 208);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(170, 23);
            txtQuantidade.TabIndex = 9;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(182, 243);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(170, 23);
            txtPreco.TabIndex = 10;
            // 
            // cbCategoria
            // 
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Items.AddRange(new object[] { "Alimentos", "Limpeza", "Bebidas Alcóolicas", "Bebidas Não Alcóolicas", "Congerlados", "Refrigerados", "Verduras", "Legumes" });
            cbCategoria.Location = new Point(182, 169);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(170, 23);
            cbCategoria.TabIndex = 11;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(64, 452);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(95, 35);
            btnCadastrar.TabIndex = 12;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizar.Location = new Point(212, 452);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(92, 35);
            btnAtualizar.TabIndex = 13;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(380, 452);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(92, 35);
            btnExcluir.TabIndex = 14;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(550, 452);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(86, 35);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // dgvProdutos
            // 
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(182, 292);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(514, 141);
            dgvProdutos.TabIndex = 16;
            dgvProdutos.CellContentClick += dgvProdutos_CellClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(22, 349);
            label8.Name = "label8";
            label8.Size = new Size(155, 17);
            label8.TabIndex = 17;
            label8.Text = "Produtos Cadastrados : ";
            label8.Click += label8_Click;
            // 
            // Produtos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(716, 508);
            Controls.Add(label8);
            Controls.Add(dgvProdutos);
            Controls.Add(btnLimpar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAtualizar);
            Controls.Add(btnCadastrar);
            Controls.Add(cbCategoria);
            Controls.Add(txtPreco);
            Controls.Add(txtQuantidade);
            Controls.Add(txtNome);
            Controls.Add(txtCodigo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Produtos";
            Text = "Produtos";
            Load += Produtos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtCodigo;
        private TextBox txtNome;
        private TextBox txtQuantidade;
        private TextBox txtPreco;
        private ComboBox cbCategoria;
        private Button btnCadastrar;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnLimpar;
        private DataGridView dgvProdutos;
        private Label label8;
    }
}