-- =====================================================================
--  StocksBD - PARTE I (atalho)
--  Script equivalente aos passos 4 a 12 do guião "StocksBD.pdf".
--  Como usar: Server Explorer > StocksBD.mdf (botão direito) > New Query
--             colar este script > Execute (Ctrl+Shift+E)
--  PSI - 12.º TGPSI - Módulo 17A - Agrupamento de Escolas de Vilela
-- =====================================================================

-- 4. Tabela Paises
CREATE TABLE [dbo].[Paises] (
    [IdPais]   VARCHAR (5)  NOT NULL,
    [NomePais] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([IdPais] ASC)
);

-- 5. Tabela UnidadesMedida
CREATE TABLE [dbo].[UnidadesMedida] (
    [IdUMed]   VARCHAR (5)  NOT NULL,
    [NomeUMed] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([IdUMed] ASC)
);

-- 6. Tabela Categorias
CREATE TABLE [dbo].[Categorias] (
    [IdCat]   VARCHAR (5)  NOT NULL PRIMARY KEY,
    [NomeCat] VARCHAR (50) NULL
);

-- 7. + 11. Tabela Produtos (com as chaves estrangeiras do passo 11)
CREATE TABLE [dbo].[Produtos] (
    [IdProd]    VARCHAR (5)    NOT NULL,
    [NomeProd]  VARCHAR (50)   NULL,
    [UMProd]    VARCHAR (5)    NULL,
    [PMedio]    DECIMAL (8, 2) NULL,
    [QtdStock]  DECIMAL (6, 2) NULL,
    [IdCatProd] VARCHAR (5)    NULL,
    PRIMARY KEY CLUSTERED ([IdProd] ASC),
    CONSTRAINT [FK_Produtos_UnidadesMedida] FOREIGN KEY ([UMProd]) REFERENCES [UnidadesMedida]([IdUMed]),
    CONSTRAINT [FK_Produtos_Categorias] FOREIGN KEY ([IdCatProd]) REFERENCES [Categorias]([IdCat])
);

-- 8. + 10. Tabela Entidades (com a chave estrangeira do passo 10)
CREATE TABLE [dbo].[Entidades] (
    [IdEnt]     VARCHAR (5)  NOT NULL,
    [NomeEnt]   VARCHAR (50) NULL,
    [EnderEnt]  VARCHAR (50) NULL,
    [CPosEnt]   VARCHAR (8)  NULL,
    [TelefEnt]  VARCHAR (15) NULL,
    [IdPaisEnt] VARCHAR (5)  NULL,
    [EmailEnt]  VARCHAR (50) NULL,
    [NIFEnt]    VARCHAR (9)  NULL,
    PRIMARY KEY CLUSTERED ([IdEnt] ASC),
    CONSTRAINT [FK_Entidades_Paises] FOREIGN KEY ([IdPaisEnt]) REFERENCES [Paises]([IdPais])
);

-- 9. + 12. Tabela MovimentosProdutos (IdMov auto-incrementado + FKs do passo 12)
CREATE TABLE [dbo].[MovimentosProdutos] (
    [IdMov]   INT            IDENTITY (1, 1) NOT NULL,
    [IdProd]  VARCHAR (5)    NULL,
    [DataMov] DATE           NULL,
    [IdEnt]   VARCHAR (5)    NULL,
    [TipoMov] CHAR (1)       NULL,
    [QtdMov]  DECIMAL (6, 2) NULL,
    PRIMARY KEY CLUSTERED ([IdMov] ASC),
    CONSTRAINT [FK_MovimentosProdutos_Produtos] FOREIGN KEY ([IdProd]) REFERENCES [Produtos]([IdProd]),
    CONSTRAINT [FK_MovimentosProdutos_Entidades] FOREIGN KEY ([IdEnt]) REFERENCES [Entidades]([IdEnt])
);
