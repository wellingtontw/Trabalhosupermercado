namespace Sistema_Supermercado
{
    partial class Compras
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Compras));
            label1 = new Label();
            cbProdutos = new ComboBox();
            label2 = new Label();
            txtQuantidade = new TextBox();
            btnAdicionar = new Button();
            label3 = new Label();
            lstCarrinho = new ListBox();
            label4 = new Label();
            txtTotal = new TextBox();
            btnFinalizar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(122, 15);
            label1.TabIndex = 0;
            label1.Text = "Selecione o Produto:";
            // 
            // cbProdutos
            // 
            cbProdutos.FormattingEnabled = true;
            cbProdutos.Location = new Point(145, 28);
            cbProdutos.Name = "cbProdutos";
            cbProdutos.Size = new Size(121, 23);
            cbProdutos.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(276, 31);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 2;
            label2.Text = "Quantidade:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(354, 28);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(117, 23);
            txtQuantidade.TabIndex = 3;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(523, 28);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(160, 23);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Adicionar ao Carrinho";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 145);
            label3.Name = "label3";
            label3.Size = new Size(119, 17);
            label3.TabIndex = 5;
            label3.Text = "Itens no Carrinho:";
            // 
            // lstCarrinho
            // 
            lstCarrinho.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstCarrinho.FormattingEnabled = true;
            lstCarrinho.ItemHeight = 20;
            lstCarrinho.Location = new Point(145, 145);
            lstCarrinho.Name = "lstCarrinho";
            lstCarrinho.Size = new Size(538, 164);
            lstCarrinho.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 352);
            label4.Name = "label4";
            label4.Size = new Size(125, 15);
            label4.TabIndex = 7;
            label4.Text = "Total da Compra (R$):";
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTotal.Location = new Point(145, 349);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 8;
            txtTotal.Text = "0,00";
            // 
            // btnFinalizar
            // 
            btnFinalizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizar.Location = new Point(489, 352);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(194, 37);
            btnFinalizar.TabIndex = 9;
            btnFinalizar.Text = "Finalizar Compra";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // Compras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(720, 448);
            Controls.Add(btnFinalizar);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(lstCarrinho);
            Controls.Add(label3);
            Controls.Add(btnAdicionar);
            Controls.Add(txtQuantidade);
            Controls.Add(label2);
            Controls.Add(cbProdutos);
            Controls.Add(label1);
            Name = "Compras";
            Text = "Compras";
            Load += Compras_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbProdutos;
        private Label label2;
        private TextBox txtQuantidade;
        private Button btnAdicionar;
        private Label label3;
        private ListBox lstCarrinho;
        private Label label4;
        private TextBox txtTotal;
        private Button btnFinalizar;
    }
}