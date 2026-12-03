using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Formulário de gestão da tabela Produtos (Ficha 1 - Grupo III). Segue o padrão do EntitiesForm.
    /// </summary>
    /// <remarks>
    /// Novidades em relação ao EntitiesForm:
    /// - duas ComboBox (unidade de medida e categoria), carregadas com os métodos do Grupo I;
    /// - dois campos numéricos com casas decimais (preço médio e stock), convertidos de texto para decimal.
    /// </remarks>
    public partial class ProductsForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public ProductsForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: carrega as duas ComboBox e põe o formulário no estado inicial.</summary>
        private void ProductsForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();

            // As ComboBox reutilizam os métodos ListUnitsOfMeasure e ListCategories (Grupo I)
            cboUnits.ValueMember = "UnitId";
            cboUnits.DisplayMember = "UnitName";
            cboUnits.DataSource = dbOperations.ListUnitsOfMeasure();

            cboCategories.ValueMember = "CategoryId";
            cboCategories.DisplayMember = "CategoryName";
            cboCategories.DataSource = dbOperations.ListCategories();

            InitializeForm();
        }

        /// <summary>Estado inicial: botões Novo/Editar/Eliminar, caixas desativadas e grelha recarregada.</summary>
        public void InitializeForm()
        {
            errorProvider.Clear();    // tira os ícones de erro que estiverem visíveis
            tsbNew.Visible = true;
            tsbEdit.Visible = true;
            tsbDelete.Visible = true;
            tsbInsert.Visible = false;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = false;
            EnableInputs(false);
            txtProductId.Enabled = false;
            dgvProducts.Enabled = true;

            RefreshProductsGrid();
            if (dgvProducts.Rows.Count > 0)
                ShowSelectedRow();
            else
                ClearInputs();     // tabela vazia: não há linha para mostrar
        }

        /// <summary>
        /// Enche a grelha com os produtos (Ficha 1 - Grupo III.2).
        /// O SELECT junta três tabelas para mostrar o nome da unidade e o nome da categoria em vez dos códigos.
        /// Os "as" dão um nome mais claro ao cabeçalho de cada coluna.
        /// </summary>
        private void RefreshProductsGrid()
        {
            string sql = "Select IdProd as Código, NomeProd as Nome, NomeUMed as Unidade, PMedio as [Preço Médio], " +
                         "QtdStock as Stock, NomeCat as Categoria " +
                         "from Produtos, UnidadesMedida, Categorias " +
                         "where UMProd = IdUMed and IdCatProd = IdCat order by 1";
            if (dbOperations.CreateProductsListing(sql))
                dgvProducts.DataSource = dbOperations.dsProducts.Tables[0];
            else
                MessageBox.Show("Não foi possível atualizar a lista de produtos", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Copia para as caixas os valores da linha selecionada na grelha (ou da primeira).</summary>
        private void ShowSelectedRow()
        {
            DataGridViewRow row;
            if (dgvProducts.SelectedRows.Count > 0)
                row = dgvProducts.SelectedRows[0];
            else
                row = dgvProducts.Rows[0];

            txtProductId.Text = row.Cells[0].Value.ToString();
            txtProductName.Text = row.Cells[1].Value.ToString();
            cboUnits.SelectedIndex = cboUnits.FindStringExact(row.Cells[2].Value.ToString());
            txtAveragePrice.Text = row.Cells[3].Value.ToString();
            txtStockQuantity.Text = row.Cells[4].Value.ToString();
            cboCategories.SelectedIndex = cboCategories.FindStringExact(row.Cells[5].Value.ToString());
        }

        /// <summary>Ao clicar numa linha da grelha (e não no cabeçalho), mostra esse produto nas caixas.</summary>
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowSelectedRow();
        }

        /// <summary>Ativa (true) ou desativa (false) as caixas, exceto a do código.</summary>
        private void EnableInputs(bool enabled)
        {
            txtProductName.Enabled = enabled;
            cboUnits.Enabled = enabled;
            cboCategories.Enabled = enabled;
            txtAveragePrice.Enabled = enabled;
            txtStockQuantity.Enabled = enabled;
        }

        /// <summary>Apaga o conteúdo de todas as caixas.</summary>
        private void ClearInputs()
        {
            txtProductId.ResetText();
            txtProductName.ResetText();
            txtAveragePrice.ResetText();
            txtStockQuantity.ResetText();
            cboUnits.SelectedIndex = -1;
            cboCategories.SelectedIndex = -1;
        }

        /// <summary>
        /// Valida os dados e devolve um produto, ou null se houver algum erro.
        /// </summary>
        /// <remarks>
        /// Validação em três camadas (Módulo 17B):
        /// 1. Formulário: escolhas nas ComboBox e conversão dos números com decimal.TryParse.
        ///    TryParse tenta a conversão: devolve false (em vez de dar erro) se o texto não for um número,
        ///    e põe o valor convertido na variável indicada com "out" (Ficha 1 - Grupo III.3).
        ///    Em Portugal o separador decimal é a vírgula: "8,50" dá 8,50; "8.50" dá 850 (Grupo III.4).
        /// 2. Classe: as propriedades de Product lançam uma ArgumentException se o valor for inválido
        ///    (código ou nome vazio ou grande demais, preço ou stock fora dos limites).
        /// 3. Base de dados: chave primária repetida, chave estrangeira, etc. (tratado na DatabaseOperations).
        /// </remarks>
        private Product ReadProduct()
        {
            errorProvider.Clear();

            // 1. Formulário
            decimal price, quantity;
            if (cboUnits.SelectedIndex == -1) { ShowError("Selecione a unidade de medida", cboUnits); return null; }
            if (cboCategories.SelectedIndex == -1) { ShowError("Selecione a categoria", cboCategories); return null; }
            if (!decimal.TryParse(txtAveragePrice.Text, out price))
            {
                ShowError("O preço médio tem de ser um número (use a vírgula nas casas decimais, ex.: 8,50)", txtAveragePrice);
                return null;
            }
            if (!decimal.TryParse(txtStockQuantity.Text, out quantity))
            {
                ShowError("A quantidade em stock tem de ser um número", txtStockQuantity);
                return null;
            }

            // 2. Classe: cada propriedade valida o seu valor.
            // A variável "campo" guarda a caixa que está a ser lida, para pôr lá o ícone e o cursor se houver erro.
            Product product = new Product();
            Control currentField = txtProductId;
            try
            {
                product.ProductId = txtProductId.Text;
                currentField = txtProductName;
                product.ProductName = txtProductName.Text;
                currentField = txtAveragePrice;
                product.AveragePrice = price;
                currentField = txtStockQuantity;
                product.StockQuantity = quantity;
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message, currentField);    // ex.Message é o texto escrito no "throw" da classe
                return null;
            }
            product.UnitId = cboUnits.SelectedValue.ToString();           // código da unidade
            product.CategoryId = cboCategories.SelectedValue.ToString();  // código da categoria
            return product;
        }

        /// <summary>Botão Novo: limpa e ativa as caixas.</summary>
        private void tsbNew_Click(object sender, EventArgs e)
        {
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbInsert.Visible = true;
            tsbCancel.Visible = true;
            dgvProducts.Enabled = false;
            ClearInputs();
            EnableInputs(true);
            txtProductId.Enabled = true;
            txtProductId.Focus();
        }

        /// <summary>Botão Inserir: valida e grava o produto novo.</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            Product product = ReadProduct();
            if (product != null)       // null = havia um erro, que já foi mostrado
            {
                ShowResult(dbOperations.InsertProduct(product));
                InitializeForm();
            }
        }

        /// <summary>Botão Editar: ativa as caixas, exceto o código.</summary>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text == "") { ShowError("Selecione o produto a editar", dgvProducts); return; }
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbUpdate.Visible = true;
            tsbCancel.Visible = true;
            dgvProducts.Enabled = false;
            EnableInputs(true);
            txtProductName.Focus();
        }

        /// <summary>Botão Atualizar: valida e grava as alterações.</summary>
        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            Product product = ReadProduct();
            if (product != null)
            {
                ShowResult(dbOperations.UpdateProduct(product));
                InitializeForm();
            }
        }

        /// <summary>Botão Eliminar: pede confirmação e elimina o produto selecionado.</summary>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text == "") { ShowError("Selecione o produto a eliminar", dgvProducts); return; }
            DialogResult answer = MessageBox.Show("Tem a certeza que pretende eliminar?" +
                "\nCódigo: " + txtProductId.Text + "\nNome: " + txtProductName.Text,
                this.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.OK)
            {
                Product product = new Product();
                product.ProductId = txtProductId.Text;
                ShowResult(dbOperations.DeleteProduct(product));
                InitializeForm();
            }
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
