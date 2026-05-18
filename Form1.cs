using System;
using System.Windows.Forms;
using MySqlConnector;

namespace Sistema_Supermercado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            try
            {
                Conexao conexao = new Conexao();

                using (MySqlConnection conn = conexao.ObterConexao())
                {
                    conn.Open();
                    MessageBox.Show("Banco conectado com sucesso!");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao conectar: " + erro.Message);
            }
        }

        private void lnkProdutos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Produtos novoForm = new Produtos();
            novoForm.Show();
        }

        private void lnkCompras_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Compras novoForm = new Compras();
            novoForm.Show();
        }

        private void lnkClientes_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Clientes novoForm = new Clientes();
            novoForm.Show();
        }

        private void lnkFornecedores_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fornecedores novoForm = new Fornecedores();
            novoForm.Show();
        }

        private void lnkRelatorios_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Relatorios novoForm = new Relatorios();
            novoForm.Show();
        }

        private void linkLabel7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Configuracao novoForm = new Configuracao();
            novoForm.Show();
        }

        private void linkLabel8_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}