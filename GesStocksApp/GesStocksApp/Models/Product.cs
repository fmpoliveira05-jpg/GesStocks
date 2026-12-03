using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela Produtos (Ficha 1 - Grupo III.1).
    /// </summary>
    /// <remarks>
    /// PMedio e QtdStock são decimal porque na base de dados são DECIMAL(8,2) e DECIMAL(6,2):
    /// números com casas decimais exatas. O tipo decimal guarda-os sem erros de arredondamento,
    /// o que não acontece com double ou float. int não serve, porque perdia as casas decimais.
    /// UMProd e IdCatProd são chaves estrangeiras para UnidadesMedida e Categorias.
    /// Validação (Módulo 17B): as propriedades verificam os valores e lançam uma ArgumentException
    /// se forem inválidos. Assim, um objeto nunca fica com dados errados, venham de onde vierem.
    /// O formulário apanha a exceção com catch (ArgumentException ex) e mostra ex.Message ao utilizador.
    /// O construtor com parâmetros não valida, porque só é usado com dados lidos da base de dados.
    /// </remarks>
    class Product
    {
        // Limites usados na validação (iguais aos da tabela Produtos)
        private const int MaxCodeLength = 5;          // VARCHAR(5)
        private const int MaxNameLength = 50;         // VARCHAR(50)
        private const decimal MaxPrice = 999999.99m;  // DECIMAL(8,2): 6 algarismos antes da vírgula
        private const decimal MaxStock = 9999.99m;    // DECIMAL(6,2): 4 algarismos antes da vírgula

        private string _productId;      // chave primária (ex.: "P001")
        private string _productName;
        private string _unitId;          // chave estrangeira -> UnidadesMedida.IdUMed
        private decimal _averagePrice;   // preço médio
        private decimal _stockQuantity;  // quantidade em stock
        private string _categoryId;      // chave estrangeira -> Categorias.IdCat

        /// <summary>Código do produto (chave primária). Obrigatório, com 5 caracteres no máximo.</summary>
        public string ProductId
        {
            get { return _productId; }
            set
            {
                // string.IsNullOrWhiteSpace: true se o texto for null, vazio ou só tiver espaços
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O código do produto é obrigatório.");
                if (value != null && value.Trim().Length > MaxCodeLength)
                    throw new ArgumentException("O código do produto tem " + value.Trim().Length + " caracteres; o máximo é " + MaxCodeLength + ".");
                _productId = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Nome do produto. Obrigatório, com 50 caracteres no máximo.</summary>
        public string ProductName
        {
            get { return _productName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome do produto é obrigatório.");
                if (value != null && value.Trim().Length > MaxNameLength)
                    throw new ArgumentException("O nome do produto tem " + value.Trim().Length + " caracteres; o máximo é " + MaxNameLength + ".");
                _productName = value == null ? "" : value.Trim();    // Trim tira os espaços do início e do fim
            }
        }

        /// <summary>Código da unidade de medida do produto.</summary>
        public string UnitId
        {
            get { return _unitId; }
            set { _unitId = value; }
        }

        /// <summary>Preço médio do produto, de 0 a 999 999,99 (DECIMAL(8,2)).</summary>
        public decimal AveragePrice
        {
            get { return _averagePrice; }
            set
            {
                if (value < 0 || value > MaxPrice)
                    throw new ArgumentException("O preço médio tem de estar entre 0 e " + MaxPrice + " euros.");
                _averagePrice = value;
            }
        }

        /// <summary>Quantidade em stock, de 0 a 9 999,99 (DECIMAL(6,2)).</summary>
        public decimal StockQuantity
        {
            get { return _stockQuantity; }
            set
            {
                if (value < 0 || value > MaxStock)
                    throw new ArgumentException("A quantidade em stock tem de estar entre 0 e " + MaxStock + ".");
                _stockQuantity = value;
            }
        }

        /// <summary>Código da categoria do produto.</summary>
        public string CategoryId
        {
            get { return _categoryId; }
            set { _categoryId = value; }
        }

        /// <summary>Construtor vazio: cria um produto sem dados.</summary>
        public Product()
        {
            _productId = "";
            _productName = "";
            _unitId = "";
            _averagePrice = 0;
            _stockQuantity = 0;
            _categoryId = "";
        }

        /// <summary>Construtor com parâmetros: cria um produto já com os dados.</summary>
        public Product(string productId, string productName, string unitId, decimal averagePrice, decimal stockQuantity, string categoryId)
        {
            _productId = productId;
            _productName = productName;
            _unitId = unitId;
            _averagePrice = averagePrice;
            _stockQuantity = stockQuantity;
            _categoryId = categoryId;
        }
    }
}
