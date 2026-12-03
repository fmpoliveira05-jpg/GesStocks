using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Listagem das entidades numa grelha, com filtros pelo código e pelo nome (Guião Entidades - frmListarEntidades).
    /// Tem o mesmo comportamento do CountryListForm.
    /// </summary>
    /// <remarks>
    /// Nota: no guião, o título diz "Codificar o frmListarPaises", mas o código é o do frmListarEntidades.
    /// </remarks>
    public partial class EntityListForm : Form
    {
        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public EntityListForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir o formulário, mostra todas as entidades.</summary>
        private void EntityListForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            InitializeForm();
        }

        /// <summary>Limpa os filtros e mostra todas as entidades.</summary>
        public void InitializeForm()
        {
            txtFilterId.ResetText();
            txtFilterName.ResetText();
            ShowEntities();
        }

        /// <summary>
        /// Enche a grelha com as entidades cujo código e nome começam pelo texto dos filtros.
        /// </summary>
        /// <remarks>
        /// Nota: o guião usa "select * from entidades paises where nomeent like '" + texto + "%' ...".
        /// Aí "paises" não é a tabela Paises: é um nome alternativo (alias) da tabela entidades.
        /// Aqui usa-se o método FilterEntities, que junta as duas tabelas (para mostrar o nome do país)
        /// e passa os filtros como parâmetros.
        /// </remarks>
        private void ShowEntities()
        {
            dgvEntities.DataSource = null;

            if (dbOperations.FilterEntities(txtFilterId.Text, txtFilterName.Text))
                dgvEntities.DataSource = dbOperations.dsEntities.Tables[0];
            else
                MessageBox.Show("Não foi possível atualizar a lista de entidades", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Botão Aplicar: aplica os filtros.</summary>
        private void btnApply_Click(object sender, EventArgs e)
        {
            ShowEntities();
        }

        /// <summary>Botão Limpar: apaga os filtros e mostra todas as entidades.</summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            InitializeForm();
        }
    }
}
