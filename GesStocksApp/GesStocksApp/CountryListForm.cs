using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;   // Guião Países - 4.a

namespace GesStocksApp
{
    /// <summary>
    /// Listagem dos países numa grelha (DataGridView), com filtros pelo código e pelo nome (Guião Países - 4).
    /// </summary>
    public partial class CountryListForm : Form
    {
        private DatabaseOperations dbOperations;   // Guião Países - 4.b

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public CountryListForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir o formulário, mostra todos os países (Guião Países - 4.c).</summary>
        private void CountryListForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            InitializeForm();
        }

        /// <summary>Limpa os filtros e mostra todos os países (Guião Países - 4.d).</summary>
        public void InitializeForm()
        {
            txtFilterId.ResetText();
            txtFilterName.ResetText();
            ShowCountries();
        }

        /// <summary>
        /// Enche a grelha com os países cujo código e nome começam pelo texto dos filtros.
        /// Com os filtros vazios, aparecem todos.
        /// </summary>
        private void ShowCountries()
        {
            dgvCountries.DataSource = null;    // limpa a grelha

            if (dbOperations.FilterCountries(txtFilterId.Text, txtFilterName.Text))
                dgvCountries.DataSource = dbOperations.dsCountries.Tables[0];  // a 1.ª (e única) tabela do resultado
            else
                MessageBox.Show("Não foi possível atualizar a lista de países", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Botão Aplicar: aplica os filtros escritos nas caixas (Guião Países - 4.e).</summary>
        private void btnApply_Click(object sender, EventArgs e)
        {
            ShowCountries();
        }

        /// <summary>Botão Limpar: apaga os filtros e volta a mostrar todos os países (Guião Países - 4.f).</summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            InitializeForm();
        }
    }
}
