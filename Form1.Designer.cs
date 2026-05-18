namespace Sistema_Supermercado
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lnkProdutos = new LinkLabel();
            lnkCompras = new LinkLabel();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lnkProdutos
            // 
            lnkProdutos.AutoSize = true;
            lnkProdutos.BackColor = SystemColors.GradientActiveCaption;
            lnkProdutos.DisabledLinkColor = Color.FromArgb(255, 128, 255);
            lnkProdutos.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkProdutos.LinkColor = Color.Black;
            lnkProdutos.Location = new Point(148, 131);
            lnkProdutos.Name = "lnkProdutos";
            lnkProdutos.Size = new Size(614, 86);
            lnkProdutos.TabIndex = 0;
            lnkProdutos.TabStop = true;
            lnkProdutos.Text = "Cadastrar Produtos";
            lnkProdutos.LinkClicked += lnkProdutos_LinkClicked;
            // 
            // lnkCompras
            // 
            lnkCompras.AutoSize = true;
            lnkCompras.BackColor = SystemColors.GradientActiveCaption;
            lnkCompras.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkCompras.LinkColor = Color.Black;
            lnkCompras.Location = new Point(181, 269);
            lnkCompras.Name = "lnkCompras";
            lnkCompras.Size = new Size(555, 86);
            lnkCompras.TabIndex = 1;
            lnkCompras.TabStop = true;
            lnkCompras.Text = "Realizar Compras";
            lnkCompras.LinkClicked += lnkCompras_LinkClicked;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveBorder;
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(lnkCompras);
            groupBox1.Controls.Add(lnkProdutos);
            groupBox1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(934, 520);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sistema de Gestão";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 521);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private LinkLabel linkLabel4;
        private LinkLabel linkLabel5;
        private LinkLabel linkLabel6;
        private LinkLabel linkLabel3;
        private LinkLabel lnkProdutos;
        private LinkLabel lnkCompras;
        private GroupBox groupBox1;
    }
}
