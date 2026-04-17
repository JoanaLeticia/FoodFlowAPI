-- ============================================
-- 1. SCRIPT DE LIMPEZA (RESET)
-- ============================================
DELETE FROM pedido_item;
DELETE FROM reservas;
DELETE FROM pedidos;
DELETE FROM atendimentos;
DELETE FROM sugestoes_chefe;
DELETE FROM itens_cardapio;
DELETE FROM parceiros_app;
DELETE FROM Mesas;
DELETE FROM Telefone;
DELETE FROM Endereco;
DELETE FROM Municipio;
DELETE FROM Estado;
DELETE FROM Administrador;
DELETE FROM Cliente;
DELETE FROM Usuario;

-- ============================================
-- 2. USUÁRIOS (Senhas: admin123)
-- ============================================
SET IDENTITY_INSERT Usuario ON;

INSERT INTO Usuario (Id, Nome, Email, Senha, Perfil) VALUES 
(1, 'Admin Sistema', 'admin@email.com', '$2a$10$7znjmDpCbnz8f82iaEWeHueDN1cueR7k5eLPS6iYO6bLI4nhxE1TW', 1),
(2, 'Joana Letícia', 'joana@email.com', '$2a$10$7znjmDpCbnz8f82iaEWeHueDN1cueR7k5eLPS6iYO6bLI4nhxE1TW', 2),
(3, 'Professor Avaliador', 'professor@unitins.br', '$2a$10$7znjmDpCbnz8f82iaEWeHueDN1cueR7k5eLPS6iYO6bLI4nhxE1TW', 2);

SET IDENTITY_INSERT Usuario OFF;

-- ============================================
-- 3. PERFIS ESPECÍFICOS
-- ============================================
INSERT INTO Administrador (Id, Cpf, data_nascimento) VALUES 
(1, '111.222.333-44', '1980-01-10');

INSERT INTO Cliente (Id) VALUES (2), (3);

-- ============================================
-- 4. ESTADO
-- ============================================
SET IDENTITY_INSERT Estado ON;
INSERT INTO Estado (Id, Nome, Sigla) VALUES
(1, 'Tocantins', 'TO'),
(2, 'São Paulo', 'SP'),
(3, 'Goiás', 'GO'),
(4, 'Rio Grande do Sul', 'RS'),
(5, 'Rio de Janeiro', 'RJ');
SET IDENTITY_INSERT Estado OFF;

-- ============================================
-- 5. MUNICIPIO
-- ============================================
SET IDENTITY_INSERT Municipio ON;
INSERT INTO Municipio (Id, Nome, estado_id) VALUES
(1, 'Porto Nacional', 1),
(2, 'Goiânia', 3),
(3, 'São Paulo', 2),
(4, 'Palmas', 1),
(5, 'Porto Alegre', 4);
SET IDENTITY_INSERT Municipio OFF;

-- ============================================
-- 6. ENDEREÇOS
-- ============================================
SET IDENTITY_INSERT Endereco ON;
INSERT INTO Endereco (Id, Logradouro, Numero, Complemento, Bairro, Cep, municipio_id, id_cliente) VALUES 
(1, 'Rua Costa Silva Pereira', '1231', NULL, 'Setor Aeroporto', '77500-000', 1, 2),
(2, 'Avenida Bandeirantes', '432', NULL, 'Vila Mariana', '74000-000', 2, 2),
(3, 'Rua Anhenguera', '78312', NULL, 'Vila Nova', '49313-641', 3, 3),
(4, 'Quadra 103 Sul', '15', 'Bloco A', 'Plano Diretor Sul', '77015-020', 4, 3);
SET IDENTITY_INSERT Endereco OFF;

-- ============================================
-- 7. TELEFONES
-- ============================================
SET IDENTITY_INSERT Telefone ON;
INSERT INTO Telefone (Id, cod_area, Numero, id_cliente) VALUES 
(1, '63', '984323854', 2),
(2, '99', '981453843', 3),
(3, '11', '992349812', 2),
(4, '61', '33445566', 3);
SET IDENTITY_INSERT Telefone OFF;

-- ============================================
-- 8. ITENS DO CARDÁPIO (Essenciais para a demonstração)
-- ============================================
SET IDENTITY_INSERT itens_cardapio ON;

-- ALMOÇO
INSERT INTO itens_cardapio (Id, Nome, Descricao, preco_base, Periodo, nome_imagem) VALUES
-- Pratos principais
(1, 'Filé à Parmegiana', 'Filé bovino empanado com molho de tomate e queijo gratinado', 45.90, 'ALMOCO', 'file-a-parmegiana.jpg'),
(2, 'Frango Grelhado', 'Peito de frango grelhado com ervas finas', 32.90, 'ALMOCO', 'frango-grelhado.jpg'),
(3, 'Picanha na Chapa', 'Picanha argentina grelhada com acompanhamentos', 58.90, 'ALMOCO', 'picanha-na-chapa.jpg'),
(4, 'Peixe à Delícia', 'Filé de peixe ao molho de camarão', 42.90, 'ALMOCO', 'peixe-a-delicia.jpg'),
(5, 'Bife Acebolado', 'Bife bovino com cebolas refogadas', 38.90, 'ALMOCO', 'bife-acebolado.jpg'),
(6, 'Strogonoff de Frango', 'Strogonoff cremoso com batata palha', 36.90, 'ALMOCO', 'strogonoff-de-frango.jpg'),
(7, 'Lasanha à Bolonhesa', 'Lasanha com molho bolonhesa e queijo', 34.90, 'ALMOCO', 'lasanha-bolonhesa.jpg'),
(8, 'Feijoada Completa', 'Feijoada tradicional com todos os acompanhamentos', 42.90, 'ALMOCO', 'feijoada-completa.jpg'),
(9, 'Costela ao Barbecue', 'Costela suína ao molho barbecue', 46.90, 'ALMOCO', 'costelinha-ao-barbecue.jpg'),
(10, 'Tilápia Grelhada', 'Tilápia grelhada com legumes', 39.90, 'ALMOCO', 'tilapia-grelhada.jpg'),
-- Massas
(11, 'Espaguete à Carbonara', 'Massa ao molho carbonara com bacon', 33.90, 'ALMOCO', 'espaguete-a-carbonara.jpg'),
(12, 'Penne ao Molho Branco', 'Penne com molho branco e frango', 32.90, 'ALMOCO', 'penne-ao-molho-branco.jpg'),
(13, 'Nhoque ao Sugo', 'Nhoque de batata ao molho sugo', 29.90, 'ALMOCO', 'nhoque-ao-sugo.jpg'),
-- Saladas e opções leves
(14,'Salada Caesar', 'Salada caesar com frango grelhado', 28.90, 'ALMOCO', 'salada-caesar.jpg'),
(15, 'Wrap de Frango', 'Wrap com frango, alface e molho especial', 26.90, 'ALMOCO', 'wrap-de-frango.jpg'),
-- Executivos
(16,'Executivo Carne', 'Arroz, feijão, bife, salada e batata frita', 24.90, 'ALMOCO', 'executivo-carne.jpg'),
(17, 'Executivo Frango', 'Arroz, feijão, frango grelhado, salada e legumes', 22.90, 'ALMOCO', 'executivo-frango.jpg'),
(18, 'Executivo Peixe', 'Arroz, feijão, peixe grelhado, salada e purê', 26.90, 'ALMOCO', 'executivo-peixe.jpg'),
(19, 'Executivo Vegetariano', 'Arroz integral, feijão, legumes grelhados e salada', 21.90, 'ALMOCO', 'executivo-vegetariano.jpg'),
(20, 'Marmitex Tradicional', 'Arroz, feijão, carne de panela, salada e farofa', 19.90, 'ALMOCO', 'marmitex-tradicional.jpg');

-- JANTAR
INSERT INTO itens_cardapio (Id, nome, descricao, preco_base, periodo, nome_imagem) VALUES
-- Pratos sofisticados
(21, 'Risoto de Camarão', 'Risoto cremoso com camarões grandes', 62.90, 'JANTAR', 'risoto-camarao.jpg'),
(22, 'Salmão ao Molho de Maracujá', 'Salmão grelhado com molho de maracujá', 68.90, 'JANTAR', 'salmao-ao-molho-de-maracuja.jpg'),
(23, 'Medalhão ao Molho Madeira', 'Medalhão bovino ao molho madeira', 72.90, 'JANTAR', 'medalhao-ao-molho-madeira.jpg'),
(24, 'Bacalhau à Portuguesa', 'Bacalhau desfiado com batatas e azeitonas', 78.90, 'JANTAR', 'bacalhau-a-portuguesa.jpg'),
(25, 'Filé Mignon ao Molho Gorgonzola', 'Filé mignon com molho gorgonzola', 69.90, 'JANTAR', 'file-mignon-ao-molho-gorgonzola.jpg'),
(26, 'Camarão à Grega', 'Camarões ao molho de tomate com queijo', 64.90, 'JANTAR', 'camarao-a-grega.jpg'),
(27, 'Polvo ao Vinagrete', 'Polvo grelhado com vinagrete especial', 82.90, 'JANTAR', 'polvo-ao-vinagrete.jpg'),
(28, 'Risoto de Cogumelos', 'Risoto com mix de cogumelos nobres', 58.90, 'JANTAR', 'risoto-de-cogumelos.jpg'),
-- Massas Premium
(29, 'Tagliatelle ao Funghi', 'Massa fresca com molho de funghi', 54.90, 'JANTAR', 'tagliatelle-ao-funghi.jpg'),
(30, 'Ravióli de Queijos', 'Ravióli recheado com quatro queijos', 52.90, 'JANTAR', 'ravioli-de-queijos.jpg'),
(31, 'Fettuccine Alfredo', 'Fettuccine ao molho alfredo com frango', 49.90, 'JANTAR', 'fettuccine-alfredo.jpg'),
-- Carnes Premium
(32, 'Picanha Premium', 'Picanha argentina 400g com acompanhamentos', 89.90, 'JANTAR', 'picanha-premium.jpg'),
(33, 'Cordeiro Assado', 'Carré de cordeiro com ervas', 95.90, 'JANTAR', 'cordeiro-assado.jpg'),
(34, 'Tournedor ao Molho de Vinho', 'Tournedor com molho de vinho tinto', 76.90, 'JANTAR', 'tournedor-ao-molho-de-vinho.jpg'),
-- Frutos do Mar
(35, 'Moqueca de Peixe', 'Moqueca capixaba tradicional', 72.90, 'JANTAR', 'moqueca-de-peixe.jpg'),
(36, 'Lagosta Thermidor', 'Lagosta ao molho thermidor gratinado', 145.90, 'JANTAR', 'lagosta-thermidor.jpg'),
-- Opções Leves
(37, 'Carpaccio de Salmão', 'Salmão em fatias finas com alcaparras', 48.90, 'JANTAR', 'carpaccio-de-salmao.jpg'),
(38, 'Salada Caprese Premium', 'Tomate, mussarela de búfala e manjericão', 38.90, 'JANTAR', 'salada-carprese-premium.jpg'),
-- Pratos Especiais
(39, 'Paella Valenciana', 'Paella tradicional com frutos do mar', 86.90, 'JANTAR', 'paella-valenciana.jpg'),
(40, 'Duck Confit', 'Pato confitado com molho de laranja', 92.90, 'JANTAR', 'duck-confit.jpg');

SET IDENTITY_INSERT itens_cardapio OFF;

-- ============================================
-- 9. SUGESTÕES DO CHEFE
-- ============================================
SET IDENTITY_INSERT sugestoes_chefe ON;
INSERT INTO sugestoes_chefe(Id, Data, item_almoco_id, item_jantar_id) VALUES
(1, CAST(GETDATE() AS DATE), 6, 21),
(2, CAST(DATEADD(day, 1, GETDATE()) AS DATE), 8, 22);
SET IDENTITY_INSERT sugestoes_chefe OFF;

-- ============================================
-- 10. MESAS PARA RESERVA
-- ============================================
SET IDENTITY_INSERT Mesas ON;
INSERT INTO Mesas (Id, Numero, Capacidade, Disponivel) VALUES 
(1, 1, 2, 1),
(2, 2, 2, 1),
(3, 3, 4, 1),
(4, 4, 4, 1),
(5, 5, 4, 1),
(6, 6, 6, 1),
(7, 7, 6, 1),
(8, 8, 8, 1),
(9, 9, 8, 1),
(10, 10, 10, 1);
SET IDENTITY_INSERT Mesas OFF;

-- ============================================
-- 11. APPS PARCEIROS
-- ============================================
SET IDENTITY_INSERT parceiros_app ON;
INSERT INTO parceiros_app (Id, Nome, percentual_comissao, taxa_fixa) VALUES
(1, 'iFood', 15.00, 3.99),
(2, 'Uber Eats', 18.00, 2.99),
(3, 'Rappi', 12.00, 4.50),
(4, 'Delivery Direto', 10.00, 5.00);
SET IDENTITY_INSERT parceiros_app OFF;

-- ============================================
-- 11. ATENDIMENTOS 
-- ============================================
SET IDENTITY_INSERT atendimentos ON;
INSERT INTO atendimentos (Id, tipo_atendimento, tipo_atendimento1, numero_mesa, endereco_entrega_id, taxa_entrega, parceiro_id) VALUES
-- 11.1 PRESENCIAL 
(1, 'PRESENCIAL', 'AtendimentoPresencial', 3, NULL, NULL, NULL),
(2, 'PRESENCIAL', 'AtendimentoPresencial', 5, NULL, NULL, NULL),
(3, 'PRESENCIAL', 'AtendimentoPresencial', 7, NULL, NULL, NULL),

-- 11.2 DELIVERY PRÓPRIO 
(4, 'DELIVERY_PROPRIO', 'AtendimentoDelivery', NULL, 1, 5.00, NULL),
(5, 'DELIVERY_PROPRIO', 'AtendimentoDelivery', NULL, 2, 5.00, NULL),
(6, 'DELIVERY_PROPRIO', 'AtendimentoDelivery', NULL, 3, 5.00, NULL),

-- 11.3 DELIVERY APP 
(7, 'DELIVERY_APLICATIVO', 'AtendimentoAplicativo', NULL, 1, NULL, 1),
(8, 'DELIVERY_APLICATIVO', 'AtendimentoAplicativo', NULL, 2, NULL, 2),
(9, 'DELIVERY_APLICATIVO', 'AtendimentoAplicativo', NULL, 4, NULL, 3);
SET IDENTITY_INSERT atendimentos OFF;

-- ============================================
-- 12. PEDIDOS
-- ============================================
SET IDENTITY_INSERT pedidos ON;
INSERT INTO pedidos (Id, ClienteId, AtendimentoId, Status, data_pedido, Periodo, valor_total) VALUES
-- Pedidos de Almoço
(1, 2, 1, 4, DATEADD(hour, -5, GETDATE()), 'ALMOCO', 85.80), -- Filé Parmegiana + Tilápia
(2, 2, 4, 4, DATEADD(hour, -1, GETDATE()), 'ALMOCO', 36.90), -- Strogonoff 
(3, 3, 2, 2, DATEADD(hour, -1, GETDATE()), 'ALMOCO', 47.80), -- Executivo Carne + Executivo Frango
(4, 3, 5, 1, DATEADD(minute, -30, GETDATE()), 'ALMOCO', 97.80), -- Picanha + Bife Acebolado

-- Pedidos de Jantar
(5, 2, 7, 0, GETDATE(), 'JANTAR', 131.80), -- Risoto de Camarão + Salmão
(6, 3, 3, 4, DATEADD(day, -2, GETDATE()), 'JANTAR', 142.80), -- Medalhão + Filé ao Gorgonzola
(7, 2, 8, 4, DATEADD(day, -3, GETDATE()), 'JANTAR', 143.80), -- Bacalhau + Camarão à Grega
(8, 3, 6, 4, DATEADD(day, -1, GETDATE()), 'JANTAR', 162.80); -- Picanha Premium + Moqueca
SET IDENTITY_INSERT pedidos OFF;

-- ============================================
-- 13. RELACIONAMENTO PEDIDO <-> ITEM (N-N)
-- ============================================
INSERT INTO pedido_item (PedidoId, ItensId) VALUES 
-- Pedido 1 (Presencial - Almoço)
(1, 1), (1, 10),
-- Pedido 2 (Delivery Próprio - Almoço)
(2, 6),
-- Pedido 3 (Presencial - Almoço)
(3, 16), (3, 17),
-- Pedido 4 (Delivery Próprio - Almoço)
(4, 3), (4, 5),
-- Pedido 5 (Delivery App - Jantar)
(5, 21), (5, 22),
-- Pedido 6 (Presencial - Jantar)
(6, 23), (6, 25),
-- Pedido 7 (Delivery App - Jantar)
(7, 24), (7, 26),
-- Pedido 8 (Delivery Próprio - Jantar)
(8, 32), (8, 35);

-- ============================================
-- 14. RESERVAS 
-- ============================================
SET IDENTITY_INSERT reservas ON;
INSERT INTO reservas (Id, UsuarioId, MesaId, data_hora, NumeroPessoas, CodigoConfirmacao, NomeConvidado, EmailConvidado, TelefoneConvidado) VALUES
-- Reservas de Usuários Cadastrados (UsuarioId preenchido, dados do convidado ficam NULL)
(1, 2, 6, DATEADD(day, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('19:30:00' AS DATETIME), 4, 'ABCD1234', NULL, NULL, NULL),
(2, 3, 8, DATEADD(day, 1, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('20:00:00' AS DATETIME), 6, 'EFGH5678', NULL, NULL, NULL),
(3, 3, 10, DATEADD(day, 2, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('19:00:00' AS DATETIME), 8, 'IJKL9012', NULL, NULL, NULL),
(4, 2, 3, DATEADD(day, 3, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('20:30:00' AS DATETIME), 2, 'MNOP3456', NULL, NULL, NULL),

-- Reserva de Convidado (UsuarioId fica NULL, e os dados do convidado são preenchidos)
(5, NULL, 5, DATEADD(day, 2, CAST(CAST(GETDATE() AS DATE) AS DATETIME)) + CAST('20:00:00' AS DATETIME), 4, 'WXYZ9876', 'Carlos Visitante', 'carlos.visitante@email.com', '63988776655');
SET IDENTITY_INSERT reservas OFF;