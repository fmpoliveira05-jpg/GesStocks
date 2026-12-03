using System;
using System.Data;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Pesquisa de movimentos entre duas datas e, se o utilizador quiser, só de um produto.
    /// Mostra também o total das entradas e o total das saídas (Ficha 1 - Desafio bónus).
    /// </summary>
    public partial class MovementSearchForm : Form
    {
        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public MovementSearchForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: carrega os produtos e propõe o período do dia 1 do mês atual até hoje.</summary>
        private void MovementSearchForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            cboProducts.ValueMember = "ProductId";
            cboProducts.DisplayMember = "ProductName";
            cboProducts.DataSource = dbOperations.ListProducts();
            cboProducts.Enabled = false;    // só fica ativa se a CheckBox for marcada

            dtpStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEndDate.Value = DateTime.Today;
        }

        /// <summary>Ao marcar/desmarcar "Só o produto", ativa/desativa a ComboBox de produtos.</summary>
        private void chkProduct_CheckedChanged(object sender, EventArgs e)
        {
            cboProducts.Enabled = chkProduct.Checked;
        }

        /// <summary>Botão Pesquisar: valida o período, mostra os movimentos e calcula os totais.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                MessageBox.Show("A data inicial não pode ser posterior à data final",
                    this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string productId = "";     // "" significa: todos os produtos
            if (chkProduct.Checked && cboProducts.SelectedValue != null)
                productId = cboProducts.SelectedValue.ToString();

            DataSet ds = dbOperations.SearchMovements(productId, dtpStartDate.Value.Date, dtpEndDate.Value.Date);
            if (ds == null)
            {
                MessageBox.Show("Não foi possível realizar a pesquisa", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DataTable table = ds.Tables[0];
            dgvSearch.DataSource = table;

            // Totais: percorre as linhas do resultado e soma a quantidade conforme o tipo
            decimal totalIn = 0, totalOut = 0;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                DataRow row = table.Rows[i];
                decimal quantity = Convert.ToDecimal(row["Quantidade"]);
                if (row["Tipo"].ToString() == "Entrada")
                    totalIn += quantity;
                else
                    totalOut += quantity;
            }
            lblTotalIn.Text = "Total de entradas: " + totalIn;
            lblTotalOut.Text = "Total de saídas: " + totalOut;
        }
    }
}
