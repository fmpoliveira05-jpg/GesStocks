using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela Paises (Guião Países - 2).
    /// Cada coluna da tabela dá origem a um campo privado e a uma propriedade pública.
    /// </summary>
    /// <remarks>
    /// Convenção usada em todo o projeto:
    /// - o campo privado tem o nome da coluna (IdPais);
    /// - a propriedade tem o mesmo nome terminado em P (CountryId).
    /// Os formulários só usam as propriedades; os campos ficam escondidos dentro da classe (encapsulamento).
    /// Validação (Módulo 17B): as propriedades verificam os valores e lançam uma ArgumentException
    /// se forem inválidos. Assim, um objeto nunca fica com dados errados, venham de onde vierem.
    /// O formulário apanha a exceção com catch (ArgumentException ex) e mostra ex.Message ao utilizador.
    /// O construtor com parâmetros não valida, porque só é usado com dados lidos da base de dados.
    /// </remarks>
    class Country
    {
        // Limites usados na validação (iguais aos da tabela Paises: VARCHAR(5) e VARCHAR(50))
        private const int MaxCodeLength = 5;
        private const int MaxNameLength = 50;

        // Campos privados: guardam os valores de uma linha da tabela
        private string _countryId;    // chave primária (ex.: "PT")
        private string _countryName;  // nome do país (ex.: "Portugal")

        /// <summary>Código do país (chave primária). Obrigatório, com 5 caracteres no máximo.</summary>
        public string CountryId
        {
            get { return _countryId; }
            set
            {
                // string.IsNullOrWhiteSpace: true se o texto for null, vazio ou só tiver espaços
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O código do país é obrigatório.");
                if (value != null && value.Trim().Length > MaxCodeLength)
                    throw new ArgumentException("O código do país tem " + value.Trim().Length + " caracteres; o máximo é " + MaxCodeLength + ".");
                _countryId = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Nome do país. Obrigatório, com 50 caracteres no máximo.</summary>
        public string CountryName
        {
            get { return _countryName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome do país é obrigatório.");
                if (value != null && value.Trim().Length > MaxNameLength)
                    throw new ArgumentException("O nome do país tem " + value.Trim().Length + " caracteres; o máximo é " + MaxNameLength + ".");
                _countryName = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>
        /// Construtor vazio: cria um país sem dados.
        /// Usa-se quando os valores são atribuídos depois, propriedade a propriedade (ex.: no botão Inserir).
        /// </summary>
        public Country()
        {
            _countryId = "";
            _countryName = "";
        }

        /// <summary>
        /// Construtor com parâmetros: cria um país já com os dados.
        /// Usa-se ao ler os registos da base de dados (DatabaseOperations.ListCountries).
        /// </summary>
        /// <param name="id">Código do país.</param>
        /// <param name="name">Nome do país.</param>
        public Country(string id, string name)
        {
            _countryId = id;
            _countryName = name;
        }
    }
}
