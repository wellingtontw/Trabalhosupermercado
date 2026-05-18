using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySqlConnector; // Conecta o C# com o MySQL!

namespace Sistema_Supermercado
{
    public partial class Produtos : Form
    {
        public Produtos()
        {
            InitializeComponent();
            ListarProdutos(); // Carrega a tabela assim que a tela abre!
        }

        // Método que busca os produtos no banco e atualiza a tabela da tela
        private void ListarProdutos()
        {
            try
            {
                Conexao con = new Conexao();
                using (MySqlConnection conexaoBanco = con.ObterConexao())
                {
                    conexaoBanco.Open();
                    string sql = "SELECT * FROM produtos";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexaoBanco))
                    {
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvProdutos.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar os produtos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. BOTÃO CADASTRAR
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao con = new Conexao();
                using (MySqlConnection conexaoBanco = con.ObterConexao())
                {
                    conexaoBanco.Open();
                    string sql = "INSERT INTO produtos (codigo_produto, nome, categoria, quantidade, preco, data_cadastro) " +
                                 "VALUES (@codigo, @nome, @categoria, @quantidade, @preco, @data)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexaoBanco))
                    {
                        cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                        cmd.Parameters.AddWithValue("@categoria", cbCategoria.Text);
                        cmd.Parameters.AddWithValue("@quantidade", int.Parse(txtQuantidade.Text));
                        cmd.Parameters.AddWithValue("@preco", decimal.Parse(txtPreco.Text.Replace(",", ".")));
                        cmd.Parameters.AddWithValue("@data", DateTime.Now.Date);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        btnLimpar_Click(sender, e); // Limpa os campos
                        ListarProdutos(); // Atualiza a tabela
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar cadastrar o produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. BOTÃO ATUALIZAR
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexao con = new Conexao();
                using (MySqlConnection conexaoBanco = con.ObterConexao())
                {
                    conexaoBanco.Open();
                    string sql = "UPDATE produtos SET nome=@nome, categoria=@categoria, quantidade=@quantidade, preco=@preco " +
                                 "WHERE codigo_produto=@codigo";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexaoBanco))
                    {
                        cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                        cmd.Parameters.AddWithValue("@categoria", cbCategoria.Text);
                        cmd.Parameters.AddWithValue("@quantidade", int.Parse(txtQuantidade.Text));
                        cmd.Parameters.AddWithValue("@preco", decimal.Parse(txtPreco.Text.Replace(",", ".")));

                        int linhasAfetadas = cmd.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                            MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnLimpar_Click(sender, e);
                            ListarProdutos();
                        }
                        else
                        {
                            MessageBox.Show("Nenhum produto encontrado com esse Código.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar atualizar o produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. BOTÃO EXCLUIR
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Tem certeza que deseja excluir este produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    Conexao con = new Conexao();
                    using (MySqlConnection conexaoBanco = con.ObterConexao())
                    {
                        conexaoBanco.Open();
                        string sql = "DELETE FROM produtos WHERE codigo_produto=@codigo";

                        using (MySqlCommand cmd = new MySqlCommand(sql, conexaoBanco))
                        {
                            cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);

                            int linhasAfetadas = cmd.ExecuteNonQuery();

                            if (linhasAfetadas > 0)
                            {
                                MessageBox.Show("Produto excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                btnLimpar_Click(sender, e);
                                ListarProdutos();
                            }
                            else
                            {
                                MessageBox.Show("Nenhum produto encontrado com esse Código.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao tentar excluir o produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 4. BOTÃO LIMPAR
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtNome.Clear();
            cbCategoria.SelectedIndex = -1;
            txtQuantidade.Clear();
            txtPreco.Clear();
            txtCodigo.Focus();
        }

        // 5. EVENTO DE CLIQUE NA TABELA (Preenche os campos automaticamente ao clicar na linha)
        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Garante que o usuário clicou em uma linha válida
            {
                DataGridViewRow linha = dgvProdutos.Rows[e.RowIndex];

                // Pega os dados das colunas da tabela e joga nas caixas de texto
                txtCodigo.Text = linha.Cells["codigo_produto"].Value.ToString();
                txtNome.Text = linha.Cells["nome"].Value.ToString();
                cbCategoria.Text = linha.Cells["categoria"].Value.ToString();
                txtQuantidade.Text = linha.Cells["quantidade"].Value.ToString();
                txtPreco.Text = linha.Cells["preco"].Value.ToString();
            }
        }

        // ====== FUNÇÕES PARA CORREÇÃO DE ERROS DO DESIGNER ======
        // Estas funções evitam que o editor visual trave por causa de cliques fantasmas antigos

        private void label8_Click(object sender, EventArgs e)
        {
            // Mantido vazio para o Designer funcionar
        }

        private void Produtos_Load(object sender, EventArgs e)
        {
            // Mantido vazio para o Designer funcionar
        }
    }
}