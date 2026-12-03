using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Formulário para registar entradas e saídas de produtos (Ficha 1 - Grupo IV).
    /// </summary>
    /// <remarks>
    /// Só tem os botões Novo, Inserir e Cancelar (Ficha 1 - Grupo IV.4): um movimento é um registo histórico
    /// e já alterou o stock do produto. Se fosse possível editá-lo ou eliminá-lo, o stock deixava de bater certo
    /// com os movimentos. Para corrigir um engano, regista-se um movimento contrário.
    /// </remarks>
    public partial class MovementsForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public MovementsForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: prepara as ComboBox e põe o formulário no estado inicial.</summary>
        private void MovementsForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();

            cboProducts.ValueMember = "ProductId";
            cboProducts.DisplayMember = "ProductName";

            cboEntities.ValueMember = "EntityId";
            cboEntities.DisplayMember = "EntityName";
            cboEntities.DataSource = dbOperations.ListEntities();

            InitializeForm();
        }

        /// <summary>Estado inicial: só o botão Novo, caixas desativadas, produtos e grelha recarregados.</summary>
        public void InitializeForm()
        {
            errorProvider.Clear();    // tira os ícones de erro que estiverem visíveis
            tsbNew.Visible = true;
            tsbInsert.Visible = false;
            tsbCancel.Visible = false;
            EnableInputs(false);

            // Os produtos são recarregados sempre: o stock de cada um muda a cada movimento
            cboProducts.DataSource = dbOperations.ListProducts();
            RefreshMovementsGrid();
        }

        /// <summary>
        /// Enche a grelha com os movimentos, do mais recente para o mais antigo (Ficha 1 - Grupo IV.3).
        /// O SELECT junta três tabelas para mostrar o nome do produto e o nome da entidade.
        /// O CASE converte 'E'/'S' em "Entrada"/"Saída".
        /// </summary>
        private void RefreshMovementsGrid()
        {
            string sql = "Select IdMov as N, DataMov as Data, NomeProd as Produto, NomeEnt as Entidade, " +
                         "case TipoMov when 'E' then 'Entrada' else 'Saída' end as Tipo, QtdMov as Quantidade " +
                         "from MovimentosProdutos m, Produtos p, Entidades e " +
                         "where m.IdProd = p.IdProd and m.IdEnt = e.IdEnt order by DataMov desc, IdMov desc";
            if (dbOperations.CreateMovementsListing(sql))
                dgvMovements.DataSource = dbOperations.dsMovements.Tables[0];
            else
                MessageBox.Show("Não foi possível atualizar a lista de movimentos", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Ativa (true) ou desativa (false) os controlos de introdução de dados.</summary>
        private void EnableInputs(bool enabled)
        {
            dtpDate.Enabled = enabled;
            cboProducts.Enabled = enabled;
            cboEntities.Enabled = enabled;
            rbIn.Enabled = enabled;
            rbOut.Enabled = enabled;
            txtQuantity.Enabled = enabled;
        }

        /// <summary>Botão Novo: limpa os controlos e propõe a data de hoje e uma entrada.</summary>
        private void tsbNew_Click(object sender, EventArgs e)
        {
            tsbNew.Visible = false;
            tsbInsert.Visible = true;
            tsbCancel.Visible = true;
            EnableInputs(true);

            dtpDate.Value = DateTime.Today;
            cboProducts.SelectedIndex = -1;
            cboEntities.SelectedIndex = -1;
            rbIn.Checked = true;
            txtQuantity.ResetText();
            cboProducts.Focus();
        }

        /// <summary>Botão Inserir: valida os dados e regista o movimento (o stock é atualizado na DatabaseOperations).</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            decimal quantity;
            if (cboProducts.SelectedIndex == -1) { ShowError("Selecione o produto", cboProducts); return; }
            if (cboEntities.SelectedIndex == -1) { ShowError("Selecione a entidade", cboEntities); return; }
            if (!decimal.TryParse(txtQuantity.Text, out quantity)) { ShowError("A quantidade tem de ser um número", txtQuantity); return; }

            // Ficha 1 - Grupo IV.6: uma saída não pode ser maior do que o stock (não se entrega o que não existe).
            // SelectedItem é o objeto Product escolhido na ComboBox, que já traz a quantidade em stock.
            Product product = (Product)cboProducts.SelectedItem;
            if (rbOut.Checked && quantity > product.StockQuantity)
            {
                ShowError("Stock insuficiente: existem apenas " + product.StockQuantity + " de " + product.ProductName, txtQuantity);
                return;
            }

            ProductMovement movement = new ProductMovement();
            movement.ProductId = cboProducts.SelectedValue.ToString();
            movement.EntityId = cboEntities.SelectedValue.ToString();
            Control currentField = dtpDate;
            try
            {
                // As propriedades validam a data (não pode ser futura), o tipo e a quantidade (Módulo 17B)
                movement.Date = dtpDate.Value.Date;      // .Date: só a data, sem as horas
                if (rbIn.Checked)
                    movement.MovementType = 'E';
                else
                    movement.MovementType = 'S';
                currentField = txtQuantity;
                movement.Quantity = quantity;
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message, currentField);
                return;
            }

            ShowResult(dbOperations.InsertMovement(movement));
            InitializeForm();
        }

        /// <summary>Botão Cancelar: volta ao estado inicial sem gravar.</summary>
        private void tsbCancel_Click(object sender, EventArgs e)
        {
            InitializeForm();
        }

        /// <summary>Mostra a mensagem devolvida pela DatabaseOperations, com o ícone de erro ou de informação.</summary>
        private void ShowResult(string outcome)
        {
            if (outcome.StartsWith("Erro"))
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Mostra o erro junto do controlo (ErrorProvider) e numa mensagem, e põe o cursor nesse controlo.</summary>
        private void ShowError(string message, Control control)
        {
            errorProvider.Clear();                     // só fica o ícone do erro atual
            errorProvider.SetError(control, message);  // ícone vermelho ao lado do campo errado
            MessageBox.Show(message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            control.Focus();
        }
    }
}
