using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela Categorias (Ficha 1 - Grupo I.4).
    /// Tem a mesma estrutura das classes Country e UnitOfMeasure.
    /// </summary>
    class Category
    {
        private string _categoryId;    // chave primária (ex.: "INF")
        private string _categoryName;  // nome da categoria (ex.: "Informática")

        /// <summary>Código da categoria (chave primária).</summary>
        public string CategoryId
        {
            get { return _categoryId; }
            set { _categoryId = value; }
        }

        /// <summary>Nome da categoria.</summary>
        public string CategoryName
        {
            get { return _categoryName; }
            set { _categoryName = value; }
        }

        /// <summary>Construtor vazio: cria uma categoria sem dados.</summary>
        public Category()
        {
            _categoryId = "";
            _categoryName = "";
        }

        /// <summary>Construtor com parâmetros: cria uma categoria já com os dados.</summary>
        /// <param name="categoryId">Código da categoria.</param>
        /// <param name="categoryName">Nome da categoria.</param>
        public Category(string categoryId, string categoryName)
        {
            _categoryId = categoryId;
            _categoryName = categoryName;
        }
    }
}
