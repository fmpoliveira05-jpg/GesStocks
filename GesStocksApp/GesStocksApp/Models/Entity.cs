using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela Entidades: fornecedores e clientes (Guião Entidades - 2).
    /// </summary>
    /// <remarks>
    /// Todos os campos são string, incluindo o NIF, o telefone e o código postal:
    /// não se fazem contas com eles e podem ter zeros à esquerda ou um hífen (ex.: "4810-000").
    /// IdPaisEnt guarda só o código do país; é uma chave estrangeira para a tabela Paises.
    /// Validação (Módulo 17B): as propriedades verificam os valores e lançam uma ArgumentException
    /// se forem inválidos. Assim, um objeto nunca fica com dados errados, venham de onde vierem.
    /// O formulário apanha a exceção com catch (ArgumentException ex) e mostra ex.Message ao utilizador.
    /// O construtor com parâmetros não valida, porque só é usado com dados lidos da base de dados.
    /// </remarks>
    class Entity
    {
        // Limites usados na validação (iguais aos da tabela Entidades)
        private const int MaxCodeLength = 5;   // VARCHAR(5)
        private const int MaxTextLength = 50;  // VARCHAR(50)
        private const int NifLength = 9;       // VARCHAR(9)

        private string _entityId;       // chave primária (ex.: "E001")
        private string _entityName;
        private string _address;     // endereço
        private string _postalCode;  // código postal, no formato 0000-000
        private string _phone;
        private string _countryId;   // chave estrangeira -> Paises.IdPais
        private string _email;
        private string _nif;

        /// <summary>Código da entidade (chave primária). Obrigatório, com 5 caracteres no máximo.</summary>
        public string EntityId
        {
            get { return _entityId; }
            set
            {
                // string.IsNullOrWhiteSpace: true se o texto for null, vazio ou só tiver espaços
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O código da entidade é obrigatório.");
                if (value != null && value.Trim().Length > MaxCodeLength)
                    throw new ArgumentException("O código da entidade tem " + value.Trim().Length + " caracteres; o máximo é " + MaxCodeLength + ".");
                _entityId = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Nome da entidade. Obrigatório, com 50 caracteres no máximo.</summary>
        public string EntityName
        {
            get { return _entityName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome da entidade é obrigatório.");
                if (value != null && value.Trim().Length > MaxTextLength)
                    throw new ArgumentException("O nome da entidade tem " + value.Trim().Length + " caracteres; o máximo é " + MaxTextLength + ".");
                _entityName = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Endereço da entidade, com 50 caracteres no máximo.</summary>
        public string Address
        {
            get { return _address; }
            set
            {
                if (value != null && value.Trim().Length > MaxTextLength)
                    throw new ArgumentException("O endereço tem " + value.Trim().Length + " caracteres; o máximo é " + MaxTextLength + ".");
                _address = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Código postal (0000-000).</summary>
        public string PostalCode
        {
            get { return _postalCode; }
            set { _postalCode = value; }
        }

        /// <summary>Telefone da entidade.</summary>
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        /// <summary>Código do país da entidade (chave estrangeira para Paises).</summary>
        public string CountryId
        {
            get { return _countryId; }
            set { _countryId = value; }
        }

        /// <summary>E-mail da entidade. Tem de ter um @ e um ponto depois do @.</summary>
        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O e-mail é obrigatório.");
                int atIndex = value.IndexOf('@');                  // -1 se não tiver @
                if (atIndex <= 0 || value.IndexOf('.', atIndex) < 0)
                    throw new ArgumentException("O e-mail \"" + value + "\" não é válido (exemplo: geral@empresa.pt).");
                if (value.Trim().Length > MaxTextLength)
                    throw new ArgumentException("O e-mail tem " + value.Trim().Length + " caracteres; o máximo é " + MaxTextLength + ".");
                _email = value.Trim();
            }
        }

        /// <summary>Número de identificação fiscal: exatamente 9 algarismos.</summary>
        public string Nif
        {
            get { return _nif; }
            set
            {
                // O NIF tem de ter exatamente 9 algarismos
                if (value == null || value.Length != NifLength)
                    throw new ArgumentException("O NIF tem de ter 9 algarismos.");
                foreach (char c in value)
                    if (!char.IsDigit(c))
                        throw new ArgumentException("O NIF só pode ter algarismos.");
                _nif = value;
            }
        }

        /// <summary>Construtor vazio: cria uma entidade sem dados.</summary>
        public Entity()
        {
            _entityId = "";
            _entityName = "";
            _address = "";
            _postalCode = "";
            _phone = "";
            _countryId = "";
            _email = "";
            _nif = "";
        }

        /// <summary>
        /// Construtor com parâmetros: cria uma entidade já com os 8 dados da tabela.
        /// Usado ao ler as entidades da base de dados (DatabaseOperations.ListEntities).
        /// </summary>
        public Entity(string entityId, string entityName, string address,
            string postalCode, string phone, string countryId,
            string email, string nif)
        {
            _entityId = entityId;
            _entityName = entityName;
            _address = address;
            _postalCode = postalCode;
            _phone = phone;
            _countryId = countryId;
            _email = email;
            _nif = nif;
        }
    }
}
