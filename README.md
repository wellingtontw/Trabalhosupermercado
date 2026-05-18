# Supermercado Aluguys - Sistema de Gestão

## 👥 Integrantes do Grupo e RAs
* Wellington Fernandes Marques - RA: 923106026
* Mateus Neves Oliveira - RA: 923105795
* Richard de Oliveira - RA: 923106027
* Guilherme Timpani Santos - RA: 923100626
* Ivamberto Soares de Lima Júnior - RA: 922208550
* Kauê Silva da Cruz - RA: 923100418
* Patrick Campos Magalhães - RA: 923103575

**Professor Orientador:** ARTHUR ANTUNES FERREIRA

---

## 📝 Descrição do Sistema
O **Supermercado Aluguys** é uma aplicação desktop robusta desenvolvida para o gerenciamento essencial de um estabelecimento comercial. O projeto aplica de forma prática os conceitos de interface gráfica, manipulação de coleções de dados, estruturas condicionais/repetição e persistência em banco de dados através de operações CRUD completas.

### Principais Funcionalidades:
1. **Cadastro de Produtos (CRUD):** Tela exclusiva para inserção, listagem em tempo real, atualização cadastral e exclusão de itens com preenchimento automatizado ao clicar na tabela.
2. **Tela de Compras/Vendas:** Menu dinâmico de seleção de produtos alimentado pelo banco de dados, controle de quantidade e gerenciamento do carrinho de compras virtual com cálculo automático de subtotais e valor total.
3. **Emissão de Nota Simples:** Geração automatizada de cupom fiscal em formato de texto impresso em tela e exportação física automática em arquivo `.txt`.

---

## 🛠️ Tecnologias Utilizadas
* **Linguagem:** C# (.NET)
* **Interface Gráfica:** Windows Forms
* **Ambiente de Desenvolvimento:** Visual Studio
* **Banco de Dados:** MySQL (via XAMPP)
* **Biblioteca de Conexão:** MySqlConnector (via NuGet)

---

## 🗄️ Como Configurar o Banco de Dados
O sistema está configurado nativamente para rodar no ambiente XAMPP utilizando a porta **3307**.

1. Inicie os módulos **Apache** e **MySQL** no *XAMPP Control Panel*.
2. Acesse o **phpMyAdmin** (`http://localhost/phpmyadmin` ou `http://localhost:3307/phpmyadmin`).
3. Crie um banco de dados chamado `supermercado`.
4. Vá na aba **SQL** ou **Importar** e execute o arquivo `supermercado.sql` contido na raiz deste projeto para criar a estrutura das tabelas.

> **Nota de Configuração de Usuário:** O sistema conecta utilizando o usuário padrão `root` sem senha via porta `3307` (`Server=127.0.0.1;Port=3307;Database=supermercado;Uid=root;Pwd=;`).

---

## 🚀 Como Executar o Projeto
1. Certifique-se de ter o **Visual Studio** instalado com suporte a Windows Forms.
2. Clone este repositório ou baixe a pasta do projeto.
3. Abra o arquivo de solução `.sln` no Visual Studio.
4. Caso necessário, restaure os pacotes NuGet do projeto para garantir a dependência do `MySqlConnector`.
5. Clique em **Iniciar (▶)** para executar o sistema.