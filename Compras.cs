using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySqlConnector; // Estabelece a conexão do C# com o MySQL

namespace Sistema_Supermercado
{
    public partial class Compras : Form
    {
        // Lista interna para armazenar os itens dinamicamente no carrinho
        private List<ItemCarrinho> carrinho = new List<ItemCarrinho>();
        private decimal totalCompra = 0;

        // Estrutura para representar cada produto adicionado ao carrinho
        private class ItemCarrinho
        {
            public string Codigo { get; set; }
            public string Nome { get; set; }
            public int Quantidade { get; set; }
            public decimal PrecoUnitario { get; set; }
            public decimal Subtotal => Quantidade * PrecoUnitario; // Cálculo automático do subtotal do item
        }

        public Compras()
        {
            InitializeComponent();
        }

        // EVENTO LOAD: Executado automaticamente assim que a tela abre
        private void Compras_Load(object sender, EventArgs e)
        {
            CarregarProdutosNoComboBox();
            txtTotal.Text = "0,00";
        }

        // Método responsável por buscar os produtos do banco de dados e preencher o ComboBox
        private void CarregarProdutosNoComboBox()
        {
            try
            {
                Conexao con = new Conexao();
                using (MySqlConnection conexaoBanco = con.ObterConexao())
                {
                    conexaoBanco.Open();
                    // Seleciona os campos necessários dos produtos cadastrados
                    string sql = "SELECT codigo_produto, nome, preco FROM produtos";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexaoBanco))
                    {
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Configura o ComboBox para mostrar o Nome, mas armazenar o Código internamente
                        cbProdutos.DataSource = dt;
                        cbProdutos.DisplayMember = "nome";
                        cbProdutos.ValueMember = "codigo_produto";
                        cbProdutos.SelectedIndex = -1; // Inicia o campo em branco
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a lista de produtos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. BOTÃO ADICIONAR AO CARRINHO
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                // Valida se um produto real foi selecionado
                if (cbProdutos.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecione um produto antes de adicionar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Valida se a quantidade inserida é um número inteiro válido e maior que zero
                if (string.IsNullOrEmpty(txtQuantidade.Text) || !int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
                {
                    MessageBox.Show("Insira uma quantidade válida e maior que zero!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Recupera os dados do produto diretamente do ComboBox selecionado
                DataRowView produtoSelecionado = (DataRowView)cbProdutos.SelectedItem;
                string codigo = produtoSelecionado["codigo_produto"].ToString();
                string nome = produtoSelecionado["nome"].ToString();
                decimal preco = Convert.ToDecimal(produtoSelecionado["preco"]);

                // Instancia o novo item do carrinho
                ItemCarrinho item = new ItemCarrinho
                {
                    Codigo = codigo,
                    Nome = nome,
                    Quantidade = qtd,
                    PrecoUnitario = preco
                };

                // Adiciona o item à lista lógica e renderiza o texto formatado no ListBox da tela
                carrinho.Add(item);
                string itemFormatado = $"{nome} (x{qtd}) - Un: R$ {preco:N2} | Subtotal: R$ {item.Subtotal:N2}";
                lstCarrinho.Items.Add(itemFormatado);

                // Atualiza o cálculo do valor total acumulado da compra
                totalCompra += item.Subtotal;
                txtTotal.Text = totalCompra.ToString("N2");

                // Reseta os campos de entrada para a inserção do próximo item
                txtQuantidade.Clear();
                cbProdutos.SelectedIndex = -1;
                cbProdutos.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao adicionar item: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. BOTÃO FINALIZAR COMPRA (Geração da Nota Simples)
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            // Impede a finalização se não houver nenhum item no carrinho
            if (carrinho.Count == 0)
            {
                MessageBox.Show("O carrinho está vazio! Adicione produtos para finalizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Montagem estruturada do cupom fiscal / nota simples utilizando StringBuilder
            StringBuilder nota = new StringBuilder();
            nota.AppendLine("=========================================");
            nota.AppendLine("          SUPERMERCADO ALUGUYS           ");
            nota.AppendLine("=========================================");
            nota.AppendLine($"Data/Hora: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            nota.AppendLine("-----------------------------------------");
            nota.AppendLine("PRODUTO          QTD   VL.UNIT   SUBTOTAL");
            nota.AppendLine("-----------------------------------------");

            foreach (var item in carrinho)
            {
                // Formatação para alinhar o texto das colunas da nota corretamente
                string nomeCopiado = item.Nome.Length > 15 ? item.Nome.Substring(0, 15) : item.Nome.PadRight(15);
                nota.AppendLine($"{nomeCopiado}  {item.Quantidade.ToString().PadRight(4)}  {item.PrecoUnitario.ToString("N2").PadRight(8)}  R$ {item.Subtotal:N2}");
            }

            nota.AppendLine("-----------------------------------------");
            nota.AppendLine($"VALOR TOTAL DA COMPRA: R$ {totalCompra.ToString("N2")}");
            nota.AppendLine("=========================================");
            nota.AppendLine("       OBRIGADO PELA PREFERÊNCIA!        ");
            nota.AppendLine("=========================================");

            // Exibe a nota simples gerada na tela utilizando o MessageBox obrigatório
            MessageBox.Show(nota.ToString(), "NOTA SIMPLES DA COMPRA", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Funcionalidade opcional: Salva uma cópia física da nota em formato .txt na pasta do sistema
            try
            {
                string caminhoArquivo = AppDomain.CurrentDomain.BaseDirectory + "Nota_Supermercado.txt";
                System.IO.File.WriteAllText(caminhoArquivo, nota.ToString());
                MessageBox.Show("Arquivo 'Nota_Supermercado.txt' gerado com sucesso na pasta do projeto!", "Nota Salva", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                // Tratamento silencioso caso o sistema encontre restrições de escrita em pastas protegidas do Windows
            }

            // Limpa completamente o estado do carrinho para permitir uma nova venda do zero
            carrinho.Clear();
            lstCarrinho.Items.Clear();
            totalCompra = 0;
            txtTotal.Text = "0,00";
            cbProdutos.SelectedIndex = -1;
        }
    }
}