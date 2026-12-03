using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;   // para usar a classe DatabaseOperations (Guião Ligação - 6)

namespace GesStocksApp
{
    /// <summary>
    /// Formulário principal: tem o menu que abre todos os outros formulários.
    /// Ao abrir, testa a ligação à base de dados.
    /// </summary>
    public partial class MainForm : Form
    {
        // Objeto que faz os acessos à base de dados (Guião Ligação - 7)
        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public MainForm()
        {
            InitializeComponent();  // cria os controlos desenhados no Designer
        }

        /// <summary>
        /// Evento Load: acontece quando o formulário é aberto, antes de aparecer (Guião Ligação - 8).
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            TestDatabaseConnection();
        }

        /// <summary>
        /// Verifica se é possível abrir a base de dados e avisa o utilizador se não for (Guião Ligação - 9).
        /// </summary>
        private void TestDatabaseConnection()
        {
            dbOperations = new DatabaseOperations();
            if (!dbOperations.TestConnection())
            {
                MessageBox.Show("Não é possível estabelecer a ligação com o servidor.\n" +
                    "Confirma que o ficheiro StocksBD.mdf existe e que não está aberto no Server Explorer.",
                    this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Opções do menu: cada uma cria um formulário novo e mostra-o com Show()
        // (Show deixa usar vários formulários ao mesmo tempo; ShowDialog bloquearia o menu)

        /// <summary>Menu Tabelas > Países (Guião Países - 3.g).</summary>
        private void mnuCountries_Click(object sender, EventArgs e)
        {
            CountriesForm form = new CountriesForm();
            form.Show();
        }

        /// <summary>Menu Tabelas > Entidades (Guião Entidades - 3.h).</summary>
        private void mnuEntities_Click(object sender, EventArgs e)
        {
            EntitiesForm form = new EntitiesForm();
            form.Show();
        }

        /// <summary>Menu Tabelas > Unidades de Medida (Ficha 1 - Grupo I).</summary>
        private void mnuUnitsOfMeasure_Click(object sender, EventArgs e)
        {
            UnitsOfMeasureForm form = new UnitsOfMeasureForm();
            form.Show();
        }

        /// <summary>Menu Tabelas > Categorias (Ficha 1 - Grupo I.4).</summary>
        private void mnuCategories_Click(object sender, EventArgs e)
        {
            CategoriesForm form = new CategoriesForm();
            form.Show();
        }

        /// <summary>Menu Tabelas > Produtos (Ficha 1 - Grupo III).</summary>
        private void mnuProducts_Click(object sender, EventArgs e)
        {
            ProductsForm form = new ProductsForm();
            form.Show();
        }

        /// <summary>Menu Movimentos (Ficha 1 - Grupo IV).</summary>
        private void mnuMovements_Click(object sender, EventArgs e)
        {
            MovementsForm form = new MovementsForm();
            form.Show();
        }

        /// <summary>Menu Pesquisas > Movimentos (Ficha 1 - Desafio bónus).</summary>
        private void mnuMovementSearch_Click(object sender, EventArgs e)
        {
            MovementSearchForm form = new MovementSearchForm();
            form.Show();
        }
    }
}
