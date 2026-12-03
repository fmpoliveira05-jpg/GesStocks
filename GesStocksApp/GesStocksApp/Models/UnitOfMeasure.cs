using System;

namespace GesStocksApp.Models
{
    /// <summary>
    /// Representa um registo da tabela UnidadesMedida (Ficha 1 - Grupo I).
    /// Tem a mesma estrutura da classe Country: um código (chave primária) e um nome.
    /// </summary>
    class UnitOfMeasure
    {
        private string _unitId;    // chave primária (ex.: "UN", "KG")
        private string _unitName;  // nome da unidade (ex.: "Unidade", "Quilograma")

        /// <summary>Código da unidade de medida (chave primária).</summary>
        public string UnitId
        {
            get { return _unitId; }
            set { _unitId = value; }
        }

        /// <summary>Nome da unidade de medida.</summary>
        public string UnitName
        {
            get { return _unitName; }
            set { _unitName = value; }
        }

        /// <summary>Construtor vazio: cria uma unidade de medida sem dados.</summary>
        public UnitOfMeasure()
        {
            _unitId = "";
            _unitName = "";
        }

        /// <summary>Construtor com parâmetros: cria uma unidade de medida já com os dados.</summary>
        /// <param name="unitId">Código da unidade.</param>
        /// <param name="unitName">Nome da unidade.</param>
        public UnitOfMeasure(string unitId, string unitName)
        {
            _unitId = unitId;
            _unitName = unitName;
        }
    }
}
