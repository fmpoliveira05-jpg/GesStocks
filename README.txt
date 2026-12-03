GESSTOCKS - APLICAÇÃO COMPLETA
PSI - 12.º TGPSI - Módulos 17A e 17B - Agrupamento de Escolas de Vilela - 2026/2027
===========================================================================

Todas as orientações que precisam de seguir estão no enunciado do trabalho prático, no Classroom.

O QUE ESTÁ NESTA PASTA
----------------------
GesStocksBD\                       Projeto onde está a base de dados
   GesStocksBD\StocksBD.mdf        A base de dados (já com os dados de teste)
   GesStocksBD\Scripts\            01_CriarTabelas.sql e 02_InserirRegistos.sql

GesStocksApp\                      A aplicação Windows Forms
   Data\DatabaseOperations.cs      Todos os acessos à base de dados (SELECT, INSERT, UPDATE, DELETE)
   Data\ErrorLogger.cs             Escreve os erros no ficheiro erros.log (pasta bin\Debug)
   Models\Country.cs, ...          Uma classe por tabela (um campo e uma propriedade por coluna)
   MainForm                        Menu e teste da ligação
   CountriesForm,                  Formulários de gestão com ListBox (código + nome)
   UnitsOfMeasureForm,
   CategoriesForm
   EntitiesForm, ProductsForm      Formulários de gestão com DataGridView e ComboBox
   CountryListForm,                Listagens com filtros
   EntityListForm
   MovementsForm                   Entradas e saídas de produtos (atualiza o stock com uma transação)
   MovementSearchForm              Pesquisa de movimentos entre duas datas, com totais

COMO ABRIR E EXECUTAR
---------------------
1. Guardem o projeto numa pasta que não esteja no OneDrive (ex.: C:\PSI\GesStocks),
   com as pastas GesStocksApp e GesStocksBD lado a lado.
2. Abram GesStocksApp\GesStocksApp.sln no Visual Studio 2022 e carreguem em F5.

SE APARECER "Não é possível estabelecer a ligação com o servidor"
----------------------------------------------------------------
- Confirmem que existe o ficheiro GesStocksBD\GesStocksBD\StocksBD.mdf.
- Se o abriram no Server Explorer, cliquem com o botão direito na ligação > Close Connection.
- Se o .mdf não abrir (versão diferente do SQL Server LocalDB): apaguem StocksBD.mdf e StocksBD_log.ldf,
  abram GesStocksBD\GesStocksBD.sln e criem uma base de dados nova com o mesmo nome
  (Add New Item > Data > Service-based Database > StocksBD.mdf). Depois, no Server Explorer:
  New Query > executem 01_CriarTabelas.sql e, a seguir, 02_InserirRegistos.sql.

TRATAMENTO DE ERROS
-------------------
1. Formulário: números convertidos com decimal.TryParse e erro junto do campo (ErrorProvider).
   O exemplo mais completo é o método ReadProduct do ProductsForm.
2. Classes: as propriedades lançam ArgumentException quando o valor não serve.
3. Base de dados: o método GetSqlErrorMessage da DatabaseOperations escolhe a mensagem pelo número
   do erro (2627 chave primária repetida, 547 chave estrangeira, 2628 texto demasiado grande).
Os erros ficam registados no ficheiro erros.log (pasta bin\Debug).
