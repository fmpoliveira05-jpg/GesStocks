GESSTOCKS - APLICAÇÃO COMPLETA
PSI - 12.º TGPSI - Módulos 17A e 17B - Agrupamento de Escolas de Vilela - 2026/2027
===========================================================================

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

O código (classes, métodos, variáveis) está em inglês; os comentários e as mensagens da aplicação
estão em português. As tabelas e as colunas da base de dados mantêm os nomes dos guiões (Paises, IdPais...).

Todo o código está comentado. No Visual Studio, passa o rato por cima do nome de um método
para leres a descrição (os comentários /// aparecem no IntelliSense).

COMO ABRIR E EXECUTAR
---------------------
1. Descompacta o zip para uma pasta que não esteja no OneDrive (ex.: C:\PSI\GesStocks).
   Mantém as duas pastas, GesStocksApp e GesStocksBD, lado a lado.
2. Abre GesStocksApp\GesStocksApp.sln no Visual Studio 2022 e carrega em F5.

A connection string (Project > Properties > Settings) usa |DataDirectory|\StocksBD.mdf em vez de um
caminho fixo. Ao arrancar, o Program.cs procura a pasta GesStocksBD\GesStocksBD e indica-a ao programa.
Por isso não é preciso mudar o caminho, seja qual for a pasta onde puseres o projeto.

SE APARECER "Não é possível estabelecer a ligação com o servidor"
----------------------------------------------------------------
- Confirma que existe o ficheiro GesStocksBD\GesStocksBD\StocksBD.mdf.
- Se o abriste no Server Explorer, clica com o botão direito na ligação > Close Connection.
- Se o .mdf não abrir no teu computador (versão diferente do SQL Server LocalDB):
  apaga StocksBD.mdf e StocksBD_log.ldf, abre GesStocksBD\GesStocksBD.sln e cria uma base de dados nova
  com o mesmo nome (Add New Item > Data > Service-based Database > StocksBD.mdf).
  Depois, no Server Explorer: New Query > executa 01_CriarTabelas.sql e, a seguir, 02_InserirRegistos.sql.

TRATAMENTO DE ERROS (MÓDULO 17B)
--------------------------------
A aplicação valida os dados em três camadas. O exemplo mais completo é o ProductsForm (método ReadProduct).
1. Formulário: ComboBox escolhida e números convertidos com decimal.TryParse.
   O erro aparece junto do campo (ErrorProvider, ícone vermelho) e numa mensagem, e o cursor vai para lá.
2. Classe: as propriedades de Country, Product, Entity e ProductMovement lançam ArgumentException
   quando o valor não serve (campo obrigatório vazio, texto maior do que a coluna, preço negativo,
   NIF sem 9 algarismos, e-mail sem @, data futura...). O formulário apanha-a com catch (ArgumentException ex).
3. Base de dados: a DatabaseOperations apanha as SqlException e o método GetSqlErrorMessage escolhe a mensagem
   pelo número do erro: 2627 chave primária repetida, 547 chave estrangeira, 2628 texto demasiado grande.
Todos os erros da base de dados ficam registados no ficheiro erros.log (pasta bin\Debug), com o StackTrace.
No Program.cs, o método OnUnhandledException trata as exceções que nenhum try/catch apanhou:
o programa mostra uma mensagem, regista o erro e continua, em vez de fechar.

Experimenta: no ProductsForm, insere um produto com o código P001 (já existe), sem nome, com o preço -5
ou com o preço abc; no EntitiesForm, escreve um NIF com 8 algarismos ou um e-mail sem @; no CountriesForm,
elimina Portugal (é usado por entidades). Depois abre o erros.log.

PARA O TEU PROJETO
------------------
Podes reaproveitar este código. O mais útil:
- a classe DatabaseOperations (os métodos Execute e CreateListing servem para qualquer tabela);
- um formulário com ListBox (CountriesForm) para tabelas com código + nome;
- um formulário com DataGridView e ComboBox (EntitiesForm, ProductsForm) para tabelas com chaves estrangeiras;
- o tratamento dos erros de chave primária (2627) e de chave estrangeira (547) no método GetSqlErrorMessage;
- a validação nas propriedades das classes (adapta as regras ao teu tema: não basta mudar os nomes);
- o ErrorProvider, a classe ErrorLogger e o método OnUnhandledException do Program.cs.
Na defesa vais ter de explicar qualquer parte do código que usares.
