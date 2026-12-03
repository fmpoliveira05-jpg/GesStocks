using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;

namespace GesStocksApp
{
    /// <summary>
    /// Formulário de gestão da tabela UnidadesMedida (Ficha 1 - Grupo I.2).
    /// Tem o mesmo comportamento do CountriesForm, mas sem o botão Listar.
    /// </summary>
    /// <remarks>
    /// Em relação ao CountriesForm só mudam os nomes: da classe (UnitOfMeasure), das propriedades
    /// (UnitId, UnitName), dos métodos da DatabaseOperations e dos controlos (txtUnitId, txtUnitName, lstUnits).
    /// A lógica é a mesma porque as duas tabelas têm a mesma estrutura: um código e um nome (Ficha 1 - Grupo I.5).
    /// </remarks>
    public partial class UnitsOfMeasureForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public UnitsOfMeasureForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: cria o objeto de acesso à BD e põe o formulário no estado inicial.</summary>
        private void UnitsOfMeasureForm_Load(object sender, EventArgs e)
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

            txtUnitId.Enabled = false;
            txtUnitName.Enabled = false;
            lstUnits.Enabled = true;

            // A ListBox mostra o nome, mas SelectedValue dá o código
            lstUnits.ValueMember = "UnitId";
            lstUnits.DisplayMember = "UnitName";
            lstUnits.DataSource = dbOperations.ListUnitsOfMeasure();
        }

        /// <summary>Ao escolher uma unidade na lista, copia o código e o nome para as caixas.</summary>
        private void lstUnits_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUnits.SelectedValue != null)
            {
                txtUnitId.Text = lstUnits.SelectedValue.ToString();
                txtUnitName.Text = lstUnits.Text;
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
            lstUnits.Enabled = false;

            txtUnitId.Enabled = true;
            txtUnitName.Enabled = true;
            txtUnitId.ResetText();
            txtUnitName.ResetText();
            txtUnitId.Focus();
        }

        /// <summary>Botão Inserir: valida e grava a unidade nova.</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            if (txtUnitId.Text == "")
                ShowError("Escreva o código da unidade de medida", txtUnitId);
            else if (txtUnitName.Text == "")
                ShowError("Escreva o nome da unidade de medida", txtUnitName);
            else
            {
                UnitOfMeasure unit = new UnitOfMeasure();
                unit.UnitId = txtUnitId.Text;
                unit.UnitName = txtUnitName.Text;
                ShowResult(dbOperations.InsertUnitOfMeasure(unit));
                InitializeForm();
            }
        }

        /// <summary>Botão Editar: ativa só o nome (o código é a chave primária).</summary>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (txtUnitId.Text == "")
            {
                ShowError("Selecione o registo a editar", lstUnits);
                return;
            }
            tsbNew.Visible = false;
            tsbInsert.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbCancel.Visible = true;
            tsbUpdate.Visible = true;
            lstUnits.Enabled = false;
            txtUnitName.Enabled = true;
            txtUnitName.Focus();
        }

        /// <summary>Botão Atualizar: valida e grava o nome novo.</summary>
        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            if (txtUnitName.Text == "")
                ShowError("Escreva o nome da unidade de medida", txtUnitName);
            else
            {
                UnitOfMeasure unit = new UnitOfMeasure();
                unit.UnitId = txtUnitId.Text;
                unit.UnitName = txtUnitName.Text;
                ShowResult(dbOperations.UpdateUnitOfMeasure(unit));
                InitializeForm();
            }
        }

        /// <summary>
        /// Botão Eliminar: pede confirmação e elimina a unidade selecionada.
        /// Experimenta eliminar "UN": aparece o erro de chave estrangeira, porque há produtos com essa unidade (Ficha 1 - Grupo I.3).
        /// </summary>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (txtUnitId.Text == "")
                ShowError("Selecione o registo a eliminar", lstUnits);
            else
            {
                DialogResult answer = MessageBox.Show("Tem a certeza que pretende eliminar?" +
                    "\nCódigo: " + txtUnitId.Text + "\nNome: " + txtUnitName.Text,
                    this.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.OK)
                {
                    UnitOfMeasure unit = new UnitOfMeasure();
                    unit.UnitId = txtUnitId.Text;
                    ShowResult(dbOperations.DeleteUnitOfMeasure(unit));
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
