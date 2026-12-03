using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Formulário de gestão da tabela Categorias (Ficha 1 - Grupo I.4).
    /// Tem o mesmo comportamento do UnitsOfMeasureForm.
    /// </summary>
    /// <remarks>
    /// Em relação ao UnitsOfMeasureForm só mudam os nomes: da classe (Category), das propriedades
    /// (CategoryId, CategoryName), dos métodos da DatabaseOperations e dos controlos (txtCategoryId, txtCategoryName, lstCategories).
    /// A lógica é a mesma porque as duas tabelas têm a mesma estrutura: um código e um nome (Ficha 1 - Grupo I.5).
    /// </remarks>
    public partial class CategoriesForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public CategoriesForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: cria o objeto de acesso à BD e põe o formulário no estado inicial.</summary>
        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            InitializeForm();
        }

        /// <summary>Estado inicial: botões Novo/Editar/Eliminar, caixas desativadas e lista recarregada.</summary>
        public void InitializeForm()
        {
            errorProvider.Clear();    // tira os ícones de erro que estiverem visíveis
            tsbNew.Visible = true;
            tsbEdit.Visible = true;
            tsbDelete.Visible = true;
            tsbInsert.Visible = false;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = false;

            txtCategoryId.Enabled = false;
            txtCategoryName.Enabled = false;
            lstCategories.Enabled = true;

            // A ListBox mostra o nome, mas SelectedValue dá o código
            lstCategories.ValueMember = "CategoryId";
            lstCategories.DisplayMember = "CategoryName";
            lstCategories.DataSource = dbOperations.ListCategories();
        }

        /// <summary>Ao escolher uma categoria na lista, copia o código e o nome para as caixas.</summary>
        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCategories.SelectedValue != null)
            {
                txtCategoryId.Text = lstCategories.SelectedValue.ToString();
                txtCategoryName.Text = lstCategories.Text;
            }
        }

        /// <summary>Botão Novo: limpa e ativa as caixas.</summary>
        private void tsbNew_Click(object sender, EventArgs e)
        {
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbInsert.Visible = true;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = true;
            lstCategories.Enabled = false;

            txtCategoryId.Enabled = true;
            txtCategoryName.Enabled = true;
            txtCategoryId.ResetText();
            txtCategoryName.ResetText();
            txtCategoryId.Focus();
        }

        /// <summary>Botão Inserir: valida e grava a categoria nova.</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            if (txtCategoryId.Text == "")
                ShowError("Escreva o código da categoria", txtCategoryId);
            else if (txtCategoryName.Text == "")
                ShowError("Escreva o nome da categoria", txtCategoryName);
            else
            {
                Category category = new Category();
                category.CategoryId = txtCategoryId.Text;
                category.CategoryName = txtCategoryName.Text;
                ShowResult(dbOperations.InsertCategory(category));
                InitializeForm();
            }
        }

        /// <summary>Botão Editar: ativa só o nome (o código é a chave primária).</summary>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (txtCategoryId.Text == "")
            {
                ShowError("Selecione o registo a editar", lstCategories);
                return;
            }
            tsbNew.Visible = false;
            tsbInsert.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbCancel.Visible = true;
            tsbUpdate.Visible = true;
            lstCategories.Enabled = false;
            txtCategoryName.Enabled = true;
            txtCategoryName.Focus();
        }

        /// <summary>Botão Atualizar: valida e grava o nome novo.</summary>
        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            if (txtCategoryName.Text == "")
                ShowError("Escreva o nome da categoria", txtCategoryName);
            else
            {
                Category category = new Category();
                category.CategoryId = txtCategoryId.Text;
                category.CategoryName = txtCategoryName.Text;
                ShowResult(dbOperations.UpdateCategory(category));
                InitializeForm();
            }
        }

        /// <summary>
        /// Botão Eliminar: pede confirmação e elimina a categoria selecionada.
        /// Uma categoria com produtos não é eliminada (erro de chave estrangeira).
        /// </summary>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (txtCategoryId.Text == "")
                ShowError("Selecione o registo a eliminar", lstCategories);
            else
            {
                DialogResult answer = MessageBox.Show("Tem a certeza que pretende eliminar?" +
                    "\nCódigo: " + txtCategoryId.Text + "\nNome: " + txtCategoryName.Text,
                    this.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.OK)
                {
                    Category category = new Category();
                    category.CategoryId = txtCategoryId.Text;
                    ShowResult(dbOperations.DeleteCategory(category));
                    InitializeForm();
                }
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
