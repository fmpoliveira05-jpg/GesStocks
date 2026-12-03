-- =====================================================================
--  StocksBD - PARTE I, passo 13 "Inserir registos nas tabelas"
--  Dados fictícios para testar a aplicação GesStocksApp.
--  Executar DEPOIS de 01_CriarTabelas.sql (a ordem dos INSERT respeita as FK).
-- =====================================================================

INSERT INTO Paises (IdPais, NomePais) VALUES
 ('PT', 'Portugal'),
 ('ES', 'Espanha'),
 ('FR', 'França'),
 ('DE', 'Alemanha'),
 ('IT', 'Itália'),
 ('BR', 'Brasil');

INSERT INTO UnidadesMedida (IdUMed, NomeUMed) VALUES
 ('UN', 'Unidade'),
 ('KG', 'Quilograma'),
 ('LT', 'Litro'),
 ('CX', 'Caixa'),
 ('MT', 'Metro');

INSERT INTO Categorias (IdCat, NomeCat) VALUES
 ('INF', 'Informática'),
 ('ESC', 'Material de Escritório'),
 ('LIM', 'Limpeza'),
 ('ELE', 'Eletricidade');

INSERT INTO Produtos (IdProd, NomeProd, UMProd, PMedio, QtdStock, IdCatProd) VALUES
 ('P001', 'Rato ótico USB',            'UN',  8.50, 40, 'INF'),
 ('P002', 'Teclado PT USB',            'UN', 14.90, 25, 'INF'),
 ('P003', 'Papel A4 80g (resma)',      'CX', 22.00, 12, 'ESC'),
 ('P004', 'Detergente multiusos',      'LT',  2.35, 30, 'LIM'),
 ('P005', 'Cabo elétrico 3x1,5mm',     'MT',  0.95, 150,'ELE'),
 ('P006', 'Pen USB 32GB',              'UN',  6.20, 60, 'INF');

INSERT INTO Entidades (IdEnt, NomeEnt, EnderEnt, CPosEnt, TelefEnt, IdPaisEnt, EmailEnt, NIFEnt) VALUES
 ('E001', 'InfoMinho, Lda',         'Rua de Santo António, 12, Guimarães', '4810-000', '253000001', 'PT', 'geral@infominho.pt',   '500000001'),
 ('E002', 'Papelaria Vilela',       'Av. Central, 45, Paredes',            '4580-000', '255000002', 'PT', 'papelaria@vilela.pt',  '500000002'),
 ('E003', 'LimpaTudo, SA',          'Zona Industrial, Lote 3, Braga',      '4700-000', '253000003', 'PT', 'vendas@limpatudo.pt',  '500000003'),
 ('E004', 'Eletro Norte, Lda',      'Rua do Comércio, 30, Porto',          '4000-150', '222000004', 'PT', 'geral@eletronorte.pt', '500000004'),
 ('E005', 'Escritório Central, SA', 'Av. da Liberdade, 100, Lisboa',       '1250-140', '213000005', 'PT', 'vendas@escritoriocentral.pt', '500000005');

INSERT INTO MovimentosProdutos (IdProd, DataMov, IdEnt, TipoMov, QtdMov) VALUES
 ('P001', '2026-10-01', 'E001', 'E', 50),
 ('P002', '2026-10-01', 'E001', 'E', 25),
 ('P006', '2026-10-02', 'E001', 'E', 60),
 ('P001', '2026-10-05', 'E002', 'S', 10),
 ('P003', '2026-10-07', 'E005', 'E', 15),
 ('P004', '2026-10-12', 'E003', 'E', 30),
 ('P005', '2026-10-15', 'E004', 'E', 150),
 ('P003', '2026-10-20', 'E002', 'S', 3);
-- Os movimentos batem certo com a quantidade em stock de cada produto
-- TipoMov: 'E' = Entrada, 'S' = Saída
