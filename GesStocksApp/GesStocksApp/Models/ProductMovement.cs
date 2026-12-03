using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela MovimentosProdutos: uma entrada ou uma saída de um produto
    /// (Guião Entidades - Movimentos Produtos e Ficha 1 - Grupo IV.1).
    /// </summary>
    /// <remarks>
    /// Cada campo tem o tipo de C# que corresponde ao tipo da coluna na base de dados:
    /// INT -> int, VARCHAR -> string, DATE -> DateTime, CHAR(1) -> char, DECIMAL -> decimal.
    /// IdMov é uma coluna IDENTITY: o número é gerado pelo SQL Server, por isso não entra no INSERT.
    /// Validação (Módulo 17B): as propriedades verificam os valores e lançam uma ArgumentException
    /// se forem inválidos. Assim, um objeto nunca fica com dados errados, venham de onde vierem.
    /// O formulário apanha a exceção com catch (ArgumentException ex) e mostra ex.Message ao utilizador.
    /// O construtor com parâmetros não valida, porque só é usado com dados lidos da base de dados.
    /// </remarks>
    class ProductMovement
    {
        // Limite usado na validação (igual ao da coluna QtdMov: DECIMAL(6,2))
        private const decimal MaxQuantity = 9999.99m;

        private int _movementId;     // número do movimento (gerado pela BD)
        private string _productId;   // chave estrangeira -> Produtos.IdProd
        private DateTime _date;      // data do movimento
        private string _entityId;    // chave estrangeira -> Entidades.IdEnt
        private char _movementType;  // 'E' = entrada, 'S' = saída
        private decimal _quantity;   // quantidade movimentada

        /// <summary>Número do movimento (IDENTITY, gerado pela base de dados).</summary>
        public int MovementId
        {
            get { return _movementId; }
            set { _movementId = value; }
        }

        /// <summary>Código do produto movimentado.</summary>
        public string ProductId
        {
            get { return _productId; }
            set { _productId = value; }
        }

        /// <summary>Data do movimento. Não pode ser uma data futura.</summary>
        public DateTime Date
        {
            get { return _date; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("A data do movimento não pode ser no futuro.");
                _date = value.Date;
            }
        }

        /// <summary>Código da entidade (fornecedor ou cliente).</summary>
        public string EntityId
        {
            get { return _entityId; }
            set { _entityId = value; }
        }

        /// <summary>Tipo de movimento: 'E' (entrada) ou 'S' (saída).</summary>
        public char MovementType
        {
            get { return _movementType; }
            set
            {
                if (value != 'E' && value != 'S')
                    throw new ArgumentException("O tipo de movimento tem de ser E (entrada) ou S (saída).");
                _movementType = value;
            }
        }

        /// <summary>Quantidade movimentada: maior do que 0 e no máximo 9 999,99 (DECIMAL(6,2)).</summary>
        public decimal Quantity
        {
            get { return _quantity; }
            set
            {
                if (value <= 0 || value > MaxQuantity)
                    throw new ArgumentException("A quantidade tem de ser maior do que 0 e no máximo " + MaxQuantity + ".");
                _quantity = value;
            }
        }

        /// <summary>Construtor vazio: cria um movimento sem dados.</summary>
        public ProductMovement()
        {
            _movementId = 0;
            _productId = "";
            _date = new DateTime(0001, 01, 01);
            _entityId = "";
            _movementType = ' ';
            _quantity = 0;
        }

        /// <summary>Construtor com parâmetros: cria um movimento já com os dados.</summary>
        public ProductMovement(int movementId, string productId, DateTime date, string entityId, char movementType, decimal quantity)
        {
            _movementId = movementId;
            _productId = productId;
            _date = date;
            _entityId = entityId;
            _movementType = movementType;
            _quantity = quantity;
        }
    }
}
