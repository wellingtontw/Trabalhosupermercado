CREATE DATABASE supermercado;
USE supermercado;

CREATE TABLE produtos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    codigo VARCHAR(20),
    nome VARCHAR(100),
    categoria VARCHAR(100),
    estoque INT,
    preco DECIMAL(10,2),
    data_cadastro DATE,
    imagem VARCHAR(255)
);

CREATE TABLE vendas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    data_venda DATETIME,
    cliente VARCHAR(100),
    pagamento VARCHAR(50),
    total DECIMAL(10,2)
);

CREATE TABLE itens_venda (
    id INT AUTO_INCREMENT PRIMARY KEY,
    venda_id INT,
    produto_id INT,
    quantidade INT,
    valor_unitario DECIMAL(10,2),
    subtotal DECIMAL(10,2),

    FOREIGN KEY (venda_id) REFERENCES vendas(id),
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);