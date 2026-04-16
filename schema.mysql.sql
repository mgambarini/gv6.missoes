SET NAMES utf8mb4;
SET time_zone = '+00:00';

CREATE DATABASE IF NOT EXISTS bazar_missionario
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_0900_ai_ci;

USE bazar_missionario;

CREATE TABLE IF NOT EXISTS tipos_expositor (
  id INT NOT NULL AUTO_INCREMENT,
  descricao VARCHAR(80) NOT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_tipos_expositor_descricao (descricao)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS tipos_expositor_item (
  id INT NOT NULL AUTO_INCREMENT,
  descricao VARCHAR(120) NOT NULL,
  classificacao ENUM('Alimentos','Artesanato','Floricultura') NOT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_tipos_expositor_item_descricao (descricao),
  KEY ix_tipos_expositor_item_classificacao (classificacao)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS expositores (
  id INT NOT NULL AUTO_INCREMENT,
  nome VARCHAR(150) NOT NULL,
  cnpj_cpf VARCHAR(18) NULL,
  responsavel VARCHAR(100) NULL,
  email VARCHAR(150) NULL,
  telefone VARCHAR(30) NULL,
  whatsapp VARCHAR(30) NULL,
  endereco VARCHAR(200) NULL,
  tipo_produto VARCHAR(200) NULL,
  percentual_contribuicao TINYINT UNSIGNED NULL,
  tipo_expositor_id INT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  data_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  observacoes VARCHAR(600) NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_expositores_nome (nome),
  KEY ix_expositores_ativo (ativo),
  KEY ix_expositores_tipo_expositor_id (tipo_expositor_id),
  CONSTRAINT fk_expositores_tipos_expositor
    FOREIGN KEY (tipo_expositor_id) REFERENCES tipos_expositor(id)
    ON DELETE SET NULL
    ON UPDATE CASCADE,
  CONSTRAINT ck_expositores_percentual
    CHECK (percentual_contribuicao IS NULL OR percentual_contribuicao <= 100)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS tipos_produto (
  id INT NOT NULL AUTO_INCREMENT,
  descricao VARCHAR(120) NOT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_tipos_produto_descricao (descricao)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS estoque_produtos (
  id INT NOT NULL AUTO_INCREMENT,
  tipo_produto_id INT NOT NULL,
  nome VARCHAR(150) NOT NULL,
  quantidade INT NOT NULL DEFAULT 0,
  data_compra DATE NOT NULL,
  valor_custo DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  valor_venda DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_estoque_produtos (tipo_produto_id, nome),
  KEY ix_estoque_produtos_tipo_produto_id (tipo_produto_id),
  KEY ix_estoque_produtos_nome (nome),
  KEY ix_estoque_produtos_data_compra (data_compra),
  CONSTRAINT fk_estoque_produtos_tipos_produto
    FOREIGN KEY (tipo_produto_id) REFERENCES tipos_produto(id)
    ON DELETE RESTRICT
    ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS tipos_evento (
  id INT NOT NULL AUTO_INCREMENT,
  descricao VARCHAR(120) NOT NULL,
  data_inclusao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_tipos_evento_descricao (descricao),
  KEY ix_tipos_evento_ativo (ativo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS eventos (
  id INT NOT NULL AUTO_INCREMENT,
  tipo_evento_id INT NULL,
  nome VARCHAR(150) NOT NULL,
  data_evento DATETIME NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_eventos_tipo_evento_id (tipo_evento_id),
  KEY ix_eventos_data_evento (data_evento),
  CONSTRAINT fk_eventos_tipos_evento
    FOREIGN KEY (tipo_evento_id) REFERENCES tipos_evento(id)
    ON DELETE SET NULL
    ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS usuarios_admin (
  id INT NOT NULL AUTO_INCREMENT,
  usuario VARCHAR(60) NOT NULL,
  senha_hash VARCHAR(255) NOT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  ultimo_login DATETIME NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_usuarios_admin_usuario (usuario)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO tipos_expositor (id, descricao, ativo)
VALUES
  (1, 'Pessoa Física', 1),
  (2, 'Pessoa Jurídica', 1),
  (3, 'Produtor Rural', 1),
  (4, 'Cooperativa', 1)
ON DUPLICATE KEY UPDATE
  descricao = VALUES(descricao),
  ativo = VALUES(ativo);
