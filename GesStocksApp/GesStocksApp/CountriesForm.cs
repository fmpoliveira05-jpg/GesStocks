using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;   // Guião Países - 3.a

namespace GesStocksApp
{
    /// <summary>
    /// Formulário de gestão da tabela Paises: ver, inserir, editar e eliminar países (Guião Países).
    /// </summary>
    /// <remarks>
    /// Funcionamento dos botões da barra (ToolStrip), igual em todos os formulários de gestão:
    /// - estado inicial: Novo, Editar, Eliminar e Listar visíveis; caixas desativadas;
    /// - Novo: limpa as caixas e mostra Inserir e Cancelar;
    /// - Editar: ativa as caixas (menos o código) e mostra Atualizar e Cancelar;
    /// - Inserir, Atualizar, Eliminar e Cancelar terminam sempre com InitializeForm() (volta ao estado inicial).
    /// </remarks>
    public partial class CountriesForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        // Objeto que faz os acessos à base de dados (Guião Países - 3.b)
        private DatabaseOperations dbOperations;

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public CountriesForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir o formulário: cria o objeto de acesso à BD e põe o formulário no estado inicial (Guião Países - 3.c).</summary>
        private void CountriesForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            InitializeForm();
        }

        /// <summary>
        /// Põe o formulário no estado inicial e recarrega a lista de países (Guião Países - 3.d).
        /// </summary>
        public void InitializeForm()
        {
            errorProvider.Clear();    // tira os ícones de erro que estiverem visíveis
            // Botões visíveis no estado inicial
            tsbNew.Visible = true;
            tsbEdit.Visible = true;
            tsbDelete.Visible = true;
            tsbList.Visible = true;
            tsbInsert.Visible = false;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = false;

            // Caixas só de leitura até se carregar em Novo ou Editar
            txtCountryId.Enabled = false;
            txtCountryName.Enabled = false;
            lstCountries.Enabled = true;

            // A ListBox mostra o nome (DisplayMember) mas guarda o código (ValueMember) de cada país
            lstCountries.ValueMember = "CountryId";
            lstCountries.DisplayMember = "CountryName";
            lstCountries.DataSource = dbOperations.ListCountries();
        }

        /// <summary>
        /// Quando se escolhe um país na ListBox, copia o código e o nome para as caixas (Guião Países - 3.e).
        /// </summary>
        private void lstCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            // SelectedValue é null quando a lista está vazia ou ainda a ser carregada
            if (lstCountries.SelectedValue != null)
            {
                txtCountryId.Text = lstCountries.SelectedValue.ToString();
                txtCountryName.Text = lstCountries.Text;
            }
        }

        /// <summary>Botão Novo: prepara o formulário para escrever um país novo (Guião Países - 3.h).</summary>
        private void tsbNew_Click(object sender, EventArgs e)
        {
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbList.Visible = false;
            tsbInsert.Visible = true;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = true;

            lstCountries.Enabled = false;      // evita mudar de país a meio da inserção
            txtCountryId.Enabled = true;
            txtCountryName.Enabled = true;

            txtCountryId.ResetText();
            txtCountryName.ResetText();

            txtCountryId.Focus();              // põe o cursor na primeira caixa
        }

        /// <summary>Botão Inserir: valida as caixas e grava o país novo (Guião Países - 3.i).</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            // Validação: nenhuma caixa obrigatória pode ficar vazia
            if (txtCountryId.Text == "")
            {
                MessageBox.Show("Escreva o código do país", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCountryId.Focus();
            }
            else if (txtCountryName.Text == "")
            {
                MessageBox.Show("Escreva o nome do país", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCountryName.Focus();
            }
            else
            {
                // Passa os dados das caixas para um objeto e entrega-o à DatabaseOperations
                Country country = new Country();
                Control currentField = txtCountryId;     // a caixa que está a ser lida (para o ícone)
                try
                {
                    // As propriedades validam o tamanho do código e do nome (Módulo 17B)
                    country.CountryId = txtCountryId.Text;
                    currentField = txtCountryName;
                    country.CountryName = txtCountryName.Text;
                }
                catch (ArgumentException ex)
                {
                    errorProvider.SetError(currentField, ex.Message);
                    MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;     // não grava
                }
                ShowResult(dbOperations.InsertCountry(country));
                InitializeForm();
            }
        }

        /// <summary>Botão Editar: ativa a caixa do nome. O código não se altera, porque é a chave primária (Guião Países - 3.k).</summary>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (txtCountryId.Text == "")
            {
                MessageBox.Show("Selecione o país a editar", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;     // sai do método sem fazer mais nada
            }
            tsbNew.Visible = false;
            tsbInsert.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbList.Visible = false;
            tsbCancel.Visible = true;
            tsbUpdate.Visible = true;

            lstCountries.Enabled = false;
            txtCountryName.Enabled = true;
            txtCountryName.Focus();
        }

        /// <summary>Botão Atualizar: valida e grava o nome novo (Guião Países - 3.l).</summary>
        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            if (txtCountryName.Text == "")
            {
                MessageBox.Show("Escreva o nome do país", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCountryName.Focus();
            }
            else
            {
                Country country = new Country();
                Control currentField = txtCountryId;     // a caixa que está a ser lida (para o ícone)
                try
                {
                    // As propriedades validam o tamanho do código e do nome (Módulo 17B)
                    country.CountryId = txtCountryId.Text;
                    currentField = txtCountryName;
                    country.CountryName = txtCountryName.Text;
                }
                catch (ArgumentException ex)
                {
                    errorProvider.SetError(currentField, ex.Message);
                    MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;     // não grava
                }
                ShowResult(dbOperations.UpdateCountry(country));
                InitializeForm();
            }
        }

        /// <summary>Botão Eliminar: pede confirmação e elimina o país selecionado (Guião Países - 3.n).</summary>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (txtCountryId.Text == "")
                MessageBox.Show("Selecione o registo a eliminar", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                // MessageBox com OK e Cancelar: devolve o botão em que o utilizador carregou
                DialogResult answer = MessageBox.Show("Tem a certeza que pretende eliminar?" +
                    "\nCódigo: " + txtCountryId.Text + "\nNome: " + txtCountryName.Text,
                    this.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.OK)
                {
                    Country country = new Country();
                    country.CountryId = txtCountryId.Text;      // para eliminar basta a chave primária
                    ShowResult(dbOperations.DeleteCountry(country));
                    InitializeForm();
                }
            }
        }

        /// <summary>Botão Cancelar: desiste da operação e volta ao estado inicial (Guião Países - 3.p).</summary>
        private void tsbCancel_Click(object sender, EventArgs e)
        {
            InitializeForm();
        }

        /// <summary>Botão Listar: abre a listagem de países com filtros (Guião Países - 3.r).</summary>
        private void tsbList_Click(object sender, EventArgs e)
        {
            CountryListForm form = new CountryListForm();
            form.Show();
        }

        /// <summary>
        /// Mostra a mensagem devolvida pela DatabaseOperations: com ícone de erro se começar por "Erro",
        /// ou com ícone de informação nos outros casos.
        /// </summary>
        /// <param name="outcome">A mensagem devolvida pelo método da DatabaseOperations.</param>
        private void ShowResult(string outcome)
        {
            if (outcome.StartsWith("Erro"))
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
