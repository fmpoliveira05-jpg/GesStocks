using System;
using System.Collections.Generic;
using System.Configuration;   // ConfigurationManager: ler a connection string do App.config (Guião Ligação - 5.a)
using System.Data;            // DataSet: tabela em memória para as grelhas (Guião Países - 3.s)
using System.Data.SqlClient;  // SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter (Guião Ligação - 5.e)

using GesStocksApp.Models;

namespace GesStocksApp.Data
{
    /// <summary>
    /// Reúne todos os acessos à base de dados StocksBD.
    /// Os formulários nunca escrevem SQL de INSERT, UPDATE ou DELETE: chamam os métodos desta classe.
    /// </summary>
    /// <remarks>
    /// Padrão usado em todos os métodos:
    /// 1. criar a ligação (SqlConnection) com a connection string;
    /// 2. abrir a ligação (Open);
    /// 3. criar o comando (SqlCommand) com a instrução SQL e os parâmetros (@...);
    /// 4. executar: ExecuteReader (SELECT para ler linha a linha), ExecuteNonQuery (INSERT, UPDATE, DELETE)
    ///    ou um SqlDataAdapter (SELECT para encher um DataSet, que depois aparece numa DataGridView);
    /// 5. o "using" fecha a ligação no fim, mesmo que aconteça um erro.
    /// Todos os valores escritos pelo utilizador seguem como parâmetros e nunca são juntos ao texto do SQL:
    /// assim evita-se o SQL Injection e os problemas com plicas (ex.: um nome como D'Ávila).
    /// </remarks>
    class DatabaseOperations
    {
        // Códigos de erro do SQL Server mais comuns (propriedade SqlException.Number)
        private const int ForeignKeyError = 547;       // o registo é usado noutra tabela, ou o código referido não existe
        private const int PrimaryKeyError = 2627;      // já existe um registo com essa chave primária
        private const int TextTooLongError = 2628;     // o texto é maior do que a coluna (ex.: 60 letras num VARCHAR(50))
        private const int TextTooLongErrorOld = 8152;  // o mesmo erro, nas versões mais antigas do SQL Server

        // Registo dos erros no ficheiro erros.log (Módulo 17B)
        private ErrorLogger logger = new ErrorLogger();

        // Texto da ligação à base de dados, lido do App.config (Guião Ligação - 5.b)
        private string _connectionString;

        // DataSets públicos: guardam o resultado das listagens para as grelhas dos formulários
        public DataSet dsCountries;  // Guião Países - 3.s
        public DataSet dsEntities;   // Guião Entidades - 3.g
        public DataSet dsProducts;   // Ficha 1 - Grupo III
        public DataSet dsMovements;  // Ficha 1 - Grupo IV

        /// <summary>
        /// Construtor: lê a connection string guardada em Project > Properties > Settings
        /// (no App.config tem o nome "GesStocksApp.Properties.Settings.Setting"). Guião Ligação - 5.c.
        /// </summary>
        public DatabaseOperations()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["GesStocksApp.Properties.Settings.Setting"];
            _connectionString = settings.ConnectionString;
        }

        /// <summary>
        /// Tenta abrir uma ligação à base de dados (Guião Ligação - 5.d).
        /// </summary>
        /// <returns>true se a ligação abriu; false se houve um erro (ex.: ficheiro .mdf não encontrado).</returns>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();    // se não conseguir abrir, lança uma SqlException
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
                return false;
            }
            return true;
        }

        // Métodos auxiliares (usados por vários métodos desta classe)

        /// <summary>
        /// Converte uma SqlException numa mensagem que o utilizador percebe.
        /// O número do erro (ex.Number) diz qual foi a regra da base de dados que falhou.
        /// </summary>
        /// <param name="ex">A exceção lançada pelo SQL Server.</param>
        /// <returns>Mensagem começada por "Erro", para o formulário a mostrar com o ícone de erro.</returns>
        private string GetSqlErrorMessage(SqlException ex)
        {
            // O erro fica registado no erros.log, com todos os pormenores, para o programador
            logger.Log("Base de dados (erro " + ex.Number + ")", ex);

            // O utilizador vê uma mensagem simples, escolhida pelo número do erro
            switch (ex.Number)
            {
                case ForeignKeyError:
                    return "Erro: o registo está a ser utilizado noutra tabela, ou o código escolhido não existe (chave estrangeira).";
                case PrimaryKeyError:
                    return "Erro: já existe um registo com esse código (chave primária).";
                case TextTooLongError:
                case TextTooLongErrorOld:
                    return "Erro: um dos textos é demasiado grande para a base de dados.";
                default:
                    return "Erro: não foi possível gravar na base de dados (erro " + ex.Number + ").";
            }
        }

        /// <summary>
        /// Executa um INSERT, UPDATE ou DELETE com parâmetros (Ficha 1 - Grupo I.1).
        /// Faz o mesmo que InsertCountry, UpdateCountry e DeleteCountry, mas sem repetir o código:
        /// os métodos de Unidades de Medida, Categorias e Produtos só indicam o SQL e os parâmetros.
        /// </summary>
        /// <param name="sql">A instrução SQL, com os valores substituídos por @parametros.</param>
        /// <param name="successMessage">A mensagem a devolver se o registo for alterado.</param>
        /// <param name="parameters">Os valores dos @parametros (o "params" deixa passar quantos forem precisos).</param>
        /// <returns>A mensagem de sucesso, "Nenhum registo foi alterado" ou uma mensagem de erro.</returns>
        private string Execute(string sql, string successMessage, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddRange(parameters);
                        // ExecuteNonQuery devolve o número de linhas alteradas
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            return successMessage;
                        return "Nenhum registo foi alterado";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
        }

        /// <summary>
        /// Executa um SELECT e devolve o resultado num DataSet (para mostrar numa DataGridView).
        /// </summary>
        /// <param name="sql">A instrução SELECT.</param>
        /// <param name="parameters">Os valores dos @parametros do SELECT, se houver.</param>
        /// <returns>O DataSet com o resultado, ou null se houve um erro.</returns>
        private DataSet CreateListing(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
                    {
                        adapter.SelectCommand.Parameters.AddRange(parameters);
                        DataSet ds = new DataSet();
                        adapter.Fill(ds);    // executa o SELECT e copia as linhas para ds.Tables[0]
                        return ds;
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
                return null;
            }
        }

        // Países (Guião Países)

        /// <summary>
        /// Lê todos os países, linha a linha, com um SqlDataReader (Guião Países - 3.f).
        /// O resultado é uma lista de objetos Country, usada para encher a ListBox e as ComboBox.
        /// </summary>
        /// <returns>A lista de países (vazia se houve um erro).</returns>
        public List<Country> ListCountries()
        {
            List<Country> list = new List<Country>();
            string sql = "select * from Paises order by NomePais";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Read() avança para a linha seguinte; devolve false quando já não há linhas
                            while (dr.Read())
                            {
                                // dr["NomeDaColuna"] dá o valor dessa coluna na linha atual
                                list.Add(new Country(dr["IdPais"].ToString(),
                                    dr["NomePais"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
                // Em caso de erro, devolve a lista como estiver (normalmente vazia)
            }
            return list;
        }

        /// <summary>
        /// Insere um país na tabela Paises (Guião Países - 3.j).
        /// </summary>
        /// <param name="country">O país a inserir, com o código e o nome preenchidos.</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string InsertCountry(Country country)
        {
            string outcome = "";
            string sql = "insert into Paises (IdPais, NomePais) values(@IdPais, @NomePais)";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Cada @parametro do SQL recebe o valor da propriedade correspondente
                        cmd.Parameters.AddWithValue("@IdPais", country.CountryId);
                        cmd.Parameters.AddWithValue("@NomePais", country.CountryName);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "País " + country.CountryName + " foi inserido";
                        else
                            outcome = "País " + country.CountryName + " não foi inserido";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        /// <summary>
        /// Altera o nome de um país. O código (chave primária) não se altera (Guião Países - 3.m).
        /// </summary>
        /// <param name="country">O país com o código a procurar e o nome novo.</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string UpdateCountry(Country country)
        {
            string outcome = "";
            string sql = "update Paises SET NomePais = @Nome WHERE IdPais = @Id";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", country.CountryId);
                        cmd.Parameters.AddWithValue("@Nome", country.CountryName);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "País com código " + country.CountryId + " foi atualizado";
                        else
                            outcome = "País com código " + country.CountryId + " não foi atualizado";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        /// <summary>
        /// Elimina um país (Guião Países - 3.o).
        /// Se o país for usado por alguma entidade, o SQL Server recusa (erro 547, chave estrangeira).
        /// </summary>
        /// <param name="country">O país a eliminar (basta o código).</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string DeleteCountry(Country country)
        {
            string outcome = "";
            string sql = "delete from Paises where IdPais = @Id";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", country.CountryId);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "País com código " + country.CountryId + " foi eliminado";
                        else
                            outcome = "País com código " + country.CountryId + " não foi eliminado";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        /// <summary>
        /// Executa um SELECT sobre os países e guarda o resultado em dsCountries (Guião Países - 3.s).
        /// </summary>
        /// <param name="sql">A instrução SELECT (escrita pelo programador, nunca pelo utilizador).</param>
        /// <returns>true se correu bem.</returns>
        public bool CreateCountriesListing(string sql)
        {
            dsCountries = CreateListing(sql);
            return dsCountries != null;
        }

        /// <summary>
        /// Filtra os países pelo início do código e do nome (botão Aplicar do CountryListForm).
        /// </summary>
        /// <remarks>
        /// Nota: no guião, o texto das caixas é juntado ao SQL ("... like '" + txtFilterName.Text + "%'").
        /// Funciona, mas permite SQL Injection: experimenta escrever  ' or 1=1 --  na caixa.
        /// Aqui o texto segue como parâmetro; o % (qualquer texto a seguir) vai no valor do parâmetro.
        /// </remarks>
        /// <param name="id">Início do código ("" = todos).</param>
        /// <param name="name">Início do nome ("" = todos).</param>
        /// <returns>true se correu bem.</returns>
        public bool FilterCountries(string id, string name)
        {
            string sql = "select IdPais as Id, NomePais as Nome from Paises " +
                         "where IdPais like @Id and NomePais like @Nome order by NomePais";
            dsCountries = CreateListing(sql,
                new SqlParameter("@Id", id + "%"),
                new SqlParameter("@Nome", name + "%"));
            return dsCountries != null;
        }

        // Entidades (Guião Entidades)

        /// <summary>
        /// Executa um SELECT sobre as entidades e guarda o resultado em dsEntities (Guião Entidades - 3.g).
        /// </summary>
        /// <param name="sql">A instrução SELECT.</param>
        /// <returns>true se correu bem.</returns>
        public bool CreateEntitiesListing(string sql)
        {
            dsEntities = CreateListing(sql);
            return dsEntities != null;
        }

        /// <summary>
        /// Filtra as entidades pelo início do código e do nome (botão Aplicar do EntityListForm).
        /// Mostra o nome do país em vez do código (junção com a tabela Paises).
        /// </summary>
        /// <param name="id">Início do código ("" = todos).</param>
        /// <param name="name">Início do nome ("" = todos).</param>
        /// <returns>true se correu bem.</returns>
        public bool FilterEntities(string id, string name)
        {
            string sql = "select IdEnt as Id, NomeEnt as Nome, EnderEnt as Endereço, CPosEnt as [Cód. Postal], " +
                         "TelefEnt as Telefone, NomePais as País, EmailEnt as Email, NIFEnt as NIF " +
                         "from Entidades e inner join Paises p on e.IdPaisEnt = p.IdPais " +
                         "where IdEnt like @Id and NomeEnt like @Nome order by IdEnt";
            dsEntities = CreateListing(sql,
                new SqlParameter("@Id", id + "%"),
                new SqlParameter("@Nome", name + "%"));
            return dsEntities != null;
        }

        /// <summary>
        /// Lê todas as entidades para uma lista (usada na ComboBox de entidades do MovementsForm).
        /// </summary>
        /// <returns>A lista de entidades, por ordem alfabética do nome.</returns>
        public List<Entity> ListEntities()
        {
            List<Entity> list = new List<Entity>();
            string sql = "select * from Entidades order by NomeEnt";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                list.Add(new Entity(dr["IdEnt"].ToString(), dr["NomeEnt"].ToString(),
                                    dr["EnderEnt"].ToString(), dr["CPosEnt"].ToString(), dr["TelefEnt"].ToString(),
                                    dr["IdPaisEnt"].ToString(), dr["EmailEnt"].ToString(), dr["NIFEnt"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
            }
            return list;
        }

        /// <summary>
        /// Insere uma entidade (Guião Entidades - Inserir).
        /// </summary>
        /// <remarks>
        /// O INSERT indica as colunas pela ordem: assim não depende da ordem das colunas na tabela.
        /// Se o código do país não existir na tabela Paises, o SQL Server recusa (erro 547).
        /// </remarks>
        /// <param name="entity">A entidade a inserir, com os 8 campos preenchidos.</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string InsertEntity(Entity entity)
        {
            string outcome = "";
            string sql = "insert into Entidades (IdEnt, NomeEnt, EnderEnt, CPosEnt, TelefEnt, IdPaisEnt, EmailEnt, NIFEnt) " +
                         "values(@Id, @Nome, @Ender, @CPos, @Telef, @Pais, @Email, @NIF)";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.EntityId);
                        cmd.Parameters.AddWithValue("@Nome", entity.EntityName);
                        cmd.Parameters.AddWithValue("@Ender", entity.Address);
                        cmd.Parameters.AddWithValue("@CPos", entity.PostalCode);
                        cmd.Parameters.AddWithValue("@Telef", entity.Phone);
                        cmd.Parameters.AddWithValue("@Pais", entity.CountryId);
                        cmd.Parameters.AddWithValue("@Email", entity.Email);
                        cmd.Parameters.AddWithValue("@NIF", entity.Nif);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "Entidade " + entity.EntityId + " foi inserida";
                        else
                            outcome = "Entidade " + entity.EntityId + " não foi inserida";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        /// <summary>
        /// Altera os dados de uma entidade, exceto o código (Guião Entidades - Atualizar).
        /// </summary>
        /// <param name="entity">A entidade com o código a procurar e os dados novos.</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string UpdateEntity(Entity entity)
        {
            string outcome = "";
            string sql = "update Entidades SET NomeEnt = @Nome, EnderEnt = @Ender, CPosEnt = @CPos, " +
                         "TelefEnt = @Telef, IdPaisEnt = @Pais, EmailEnt = @Email, " +
                         "NIFEnt = @NIF WHERE IdEnt = @Id";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.EntityId);
                        cmd.Parameters.AddWithValue("@Nome", entity.EntityName);
                        cmd.Parameters.AddWithValue("@Ender", entity.Address);
                        cmd.Parameters.AddWithValue("@CPos", entity.PostalCode);
                        cmd.Parameters.AddWithValue("@Telef", entity.Phone);
                        cmd.Parameters.AddWithValue("@Pais", entity.CountryId);
                        cmd.Parameters.AddWithValue("@Email", entity.Email);
                        cmd.Parameters.AddWithValue("@NIF", entity.Nif);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "Entidade " + entity.EntityId + " foi atualizada";
                        else
                            outcome = "Entidade " + entity.EntityId + " não foi atualizada";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        /// <summary>
        /// Elimina uma entidade (Guião Entidades - Eliminar).
        /// Se a entidade tiver movimentos registados, o SQL Server recusa (erro 547).
        /// </summary>
        /// <param name="entity">A entidade a eliminar (basta o código).</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string DeleteEntity(Entity entity)
        {
            string outcome = "";
            string sql = "delete from Entidades where IdEnt = @Id";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.EntityId);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                            outcome = "Entidade " + entity.EntityId + " foi eliminada";
                        else
                            outcome = "Entidade " + entity.EntityId + " não foi eliminada";
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return outcome;
        }

        // Unidades de medida (Ficha 1 - Grupo I)
        // Os métodos Insert, Update e Delete só indicam o SQL e os parâmetros:
        // o trabalho de abrir a ligação e executar é feito pelo método Execute.

        /// <summary>Lê todas as unidades de medida (para a ListBox do UnitsOfMeasureForm e a ComboBox do ProductsForm).</summary>
        /// <returns>A lista de unidades de medida, por ordem alfabética do nome.</returns>
        public List<UnitOfMeasure> ListUnitsOfMeasure()
        {
            List<UnitOfMeasure> list = new List<UnitOfMeasure>();
            string sql = "select * from UnidadesMedida order by NomeUMed";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                list.Add(new UnitOfMeasure(dr["IdUMed"].ToString(), dr["NomeUMed"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
            }
            return list;
        }

        /// <summary>Insere uma unidade de medida.</summary>
        public string InsertUnitOfMeasure(UnitOfMeasure unit)
        {
            string sql = "insert into UnidadesMedida (IdUMed, NomeUMed) values(@Id, @Nome)";
            return Execute(sql, "Unidade de medida " + unit.UnitName + " foi inserida",
                new SqlParameter("@Id", unit.UnitId), new SqlParameter("@Nome", unit.UnitName));
        }

        /// <summary>Altera o nome de uma unidade de medida.</summary>
        public string UpdateUnitOfMeasure(UnitOfMeasure unit)
        {
            string sql = "update UnidadesMedida SET NomeUMed = @Nome WHERE IdUMed = @Id";
            return Execute(sql, "Unidade de medida " + unit.UnitId + " foi atualizada",
                new SqlParameter("@Id", unit.UnitId), new SqlParameter("@Nome", unit.UnitName));
        }

        /// <summary>
        /// Elimina uma unidade de medida.
        /// Uma unidade usada por algum produto (ex.: "UN") não é eliminada: erro 547 (Ficha 1 - Grupo I.3).
        /// </summary>
        public string DeleteUnitOfMeasure(UnitOfMeasure unit)
        {
            string sql = "delete from UnidadesMedida where IdUMed = @Id";
            return Execute(sql, "Unidade de medida " + unit.UnitId + " foi eliminada",
                new SqlParameter("@Id", unit.UnitId));
        }

        // Categorias (Ficha 1 - Grupo I.4) - igual às unidades de medida

        /// <summary>Lê todas as categorias (para a ListBox do CategoriesForm e a ComboBox do ProductsForm).</summary>
        /// <returns>A lista de categorias, por ordem alfabética do nome.</returns>
        public List<Category> ListCategories()
        {
            List<Category> list = new List<Category>();
            string sql = "select * from Categorias order by NomeCat";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                list.Add(new Category(dr["IdCat"].ToString(), dr["NomeCat"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
            }
            return list;
        }

        /// <summary>Insere uma categoria.</summary>
        public string InsertCategory(Category category)
        {
            string sql = "insert into Categorias (IdCat, NomeCat) values(@Id, @Nome)";
            return Execute(sql, "Categoria " + category.CategoryName + " foi inserida",
                new SqlParameter("@Id", category.CategoryId), new SqlParameter("@Nome", category.CategoryName));
        }

        /// <summary>Altera o nome de uma categoria.</summary>
        public string UpdateCategory(Category category)
        {
            string sql = "update Categorias SET NomeCat = @Nome WHERE IdCat = @Id";
            return Execute(sql, "Categoria " + category.CategoryId + " foi atualizada",
                new SqlParameter("@Id", category.CategoryId), new SqlParameter("@Nome", category.CategoryName));
        }

        /// <summary>Elimina uma categoria (recusado se houver produtos dessa categoria).</summary>
        public string DeleteCategory(Category category)
        {
            string sql = "delete from Categorias where IdCat = @Id";
            return Execute(sql, "Categoria " + category.CategoryId + " foi eliminada",
                new SqlParameter("@Id", category.CategoryId));
        }

        // Produtos (Ficha 1 - Grupo III)

        /// <summary>
        /// Executa um SELECT sobre os produtos e guarda o resultado em dsProducts (grelha do ProductsForm).
        /// </summary>
        public bool CreateProductsListing(string sql)
        {
            dsProducts = CreateListing(sql);
            return dsProducts != null;
        }

        /// <summary>
        /// Lê todos os produtos para uma lista (ComboBox de produtos do MovementsForm e do MovementSearchForm).
        /// Cada objeto traz a quantidade em stock, usada para validar as saídas (Ficha 1 - Grupo IV.6).
        /// </summary>
        /// <returns>A lista de produtos, por ordem alfabética do nome.</returns>
        public List<Product> ListProducts()
        {
            List<Product> list = new List<Product>();
            string sql = "select * from Produtos order by NomeProd";
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                // As colunas numéricas aceitam NULL: nesse caso usa-se 0.
                                // DBNull.Value é a forma de o C# representar um NULL vindo da base de dados.
                                decimal price = 0, stock = 0;
                                if (dr["PMedio"] != DBNull.Value)
                                    price = Convert.ToDecimal(dr["PMedio"]);
                                if (dr["QtdStock"] != DBNull.Value)
                                    stock = Convert.ToDecimal(dr["QtdStock"]);

                                list.Add(new Product(dr["IdProd"].ToString(), dr["NomeProd"].ToString(),
                                    dr["UMProd"].ToString(), price, stock, dr["IdCatProd"].ToString()));
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Log("Base de dados", ex);
            }
            return list;
        }

        /// <summary>Insere um produto.</summary>
        public string InsertProduct(Product product)
        {
            string sql = "insert into Produtos (IdProd, NomeProd, UMProd, PMedio, QtdStock, IdCatProd) " +
                         "values(@Id, @Nome, @UM, @PMedio, @Qtd, @Cat)";
            return Execute(sql, "Produto " + product.ProductName + " foi inserido",
                new SqlParameter("@Id", product.ProductId), new SqlParameter("@Nome", product.ProductName),
                new SqlParameter("@UM", product.UnitId), new SqlParameter("@PMedio", product.AveragePrice),
                new SqlParameter("@Qtd", product.StockQuantity), new SqlParameter("@Cat", product.CategoryId));
        }

        /// <summary>Altera os dados de um produto, exceto o código.</summary>
        public string UpdateProduct(Product product)
        {
            string sql = "update Produtos SET NomeProd = @Nome, UMProd = @UM, PMedio = @PMedio, " +
                         "QtdStock = @Qtd, IdCatProd = @Cat WHERE IdProd = @Id";
            return Execute(sql, "Produto " + product.ProductId + " foi atualizado",
                new SqlParameter("@Id", product.ProductId), new SqlParameter("@Nome", product.ProductName),
                new SqlParameter("@UM", product.UnitId), new SqlParameter("@PMedio", product.AveragePrice),
                new SqlParameter("@Qtd", product.StockQuantity), new SqlParameter("@Cat", product.CategoryId));
        }

        /// <summary>Elimina um produto (recusado se o produto tiver movimentos).</summary>
        public string DeleteProduct(Product product)
        {
            string sql = "delete from Produtos where IdProd = @Id";
            return Execute(sql, "Produto " + product.ProductId + " foi eliminado",
                new SqlParameter("@Id", product.ProductId));
        }

        // Movimentos (Ficha 1 - Grupo IV)

        /// <summary>
        /// Executa um SELECT sobre os movimentos e guarda o resultado em dsMovements (grelha do MovementsForm).
        /// </summary>
        public bool CreateMovementsListing(string sql)
        {
            dsMovements = CreateListing(sql);
            return dsMovements != null;
        }

        /// <summary>
        /// Regista um movimento e atualiza o stock do produto (Ficha 1 - Grupos IV.2 e IV.5).
        /// </summary>
        /// <remarks>
        /// São duas instruções: o INSERT do movimento e o UPDATE do stock. Ficam numa TRANSAÇÃO:
        /// ou são feitas as duas (Commit), ou nenhuma. Se a segunda falhar, o "using" fecha a transação
        /// sem Commit e o SQL Server desfaz a primeira (Rollback). Assim, o stock bate sempre certo com os movimentos.
        /// IdMov não entra no INSERT: é uma coluna IDENTITY, gerada pela base de dados.
        /// </remarks>
        /// <param name="movement">O movimento a registar.</param>
        /// <returns>Mensagem com o resultado da operação.</returns>
        public string InsertMovement(ProductMovement movement)
        {
            string movementSql = "insert into MovimentosProdutos (IdProd, DataMov, IdEnt, TipoMov, QtdMov) " +
                            "values(@Prod, @Data, @Ent, @Tipo, @Qtd)";

            // O novo valor do stock calcula-se a partir do valor atual: entrada soma, saída subtrai
            string stockSql;
            if (movement.MovementType == 'E')
                stockSql = "update Produtos set QtdStock = QtdStock + @Qtd where IdProd = @Prod";
            else
                stockSql = "update Produtos set QtdStock = QtdStock - @Qtd where IdProd = @Prod";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tr = conn.BeginTransaction())
                    {
                        // 1.ª instrução: registar o movimento (o comando recebe a transação "tr")
                        using (SqlCommand cmd = new SqlCommand(movementSql, conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@Prod", movement.ProductId);
                            cmd.Parameters.AddWithValue("@Data", movement.Date);
                            cmd.Parameters.AddWithValue("@Ent", movement.EntityId);
                            cmd.Parameters.AddWithValue("@Tipo", movement.MovementType.ToString());
                            cmd.Parameters.AddWithValue("@Qtd", movement.Quantity);
                            cmd.ExecuteNonQuery();
                        }
                        // 2.ª instrução: atualizar o stock do produto
                        using (SqlCommand cmd = new SqlCommand(stockSql, conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@Prod", movement.ProductId);
                            cmd.Parameters.AddWithValue("@Qtd", movement.Quantity);
                            cmd.ExecuteNonQuery();
                        }
                        // Só aqui as duas alterações ficam gravadas
                        tr.Commit();
                    }
                }
            }
            catch (SqlException ex)
            {
                return GetSqlErrorMessage(ex);
            }
            return "Movimento registado e stock atualizado";
        }

        /// <summary>
        /// Pesquisa os movimentos entre duas datas e, opcionalmente, de um só produto (Ficha 1 - Desafio bónus).
        /// </summary>
        /// <remarks>
        /// O SQL é montado em partes: a condição do produto só é acrescentada se for escolhido um produto.
        /// Mesmo assim, todos os valores seguem como parâmetros.
        /// </remarks>
        /// <param name="productId">Código do produto, ou "" para todos os produtos.</param>
        /// <param name="startDate">Data inicial (inclusive).</param>
        /// <param name="endDate">Data final (inclusive).</param>
        /// <returns>O DataSet com os movimentos, ou null se houve um erro.</returns>
        public DataSet SearchMovements(string productId, DateTime startDate, DateTime endDate)
        {
            string sql = "select DataMov as Data, NomeProd as Produto, NomeEnt as Entidade, " +
                         "case TipoMov when 'E' then 'Entrada' else 'Saída' end as Tipo, QtdMov as Quantidade " +
                         "from MovimentosProdutos m " +
                         "inner join Produtos p on m.IdProd = p.IdProd " +
                         "inner join Entidades e on m.IdEnt = e.IdEnt " +
                         "where DataMov between @Inicio and @Fim";
            if (productId != "")
                sql += " and m.IdProd = @Prod";
            sql += " order by DataMov";

            if (productId != "")
                return CreateListing(sql, new SqlParameter("@Inicio", startDate),
                    new SqlParameter("@Fim", endDate), new SqlParameter("@Prod", productId));
            return CreateListing(sql, new SqlParameter("@Inicio", startDate), new SqlParameter("@Fim", endDate));
        }
    }
}
