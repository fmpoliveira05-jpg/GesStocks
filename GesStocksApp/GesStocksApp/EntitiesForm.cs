using System;
using System.Windows.Forms;
using GesStocksApp.Data;
using GesStocksApp.Models;   // Guião Entidades - 3.a

namespace GesStocksApp
{
    /// <summary>
    /// Formulário de gestão da tabela Entidades (fornecedores e clientes) - Guião Entidades.
    /// </summary>
    /// <remarks>
    /// Diferenças em relação ao CountriesForm:
    /// - a lista é uma DataGridView (dgvEntities) em vez de uma ListBox, porque há muitas colunas;
    /// - o país escolhe-se numa ComboBox (cboCountries), que mostra o nome mas guarda o código;
    /// - o código postal usa uma MaskedTextBox com a máscara 0000-000.
    /// </remarks>
    public partial class EntitiesForm : Form
    {
        // ErrorProvider (Módulo 17B): mostra um ícone vermelho ao lado do campo errado.
        // Passando o rato por cima do ícone, aparece a mensagem de erro.
        private ErrorProvider errorProvider = new ErrorProvider();

        private DatabaseOperations dbOperations;   // Guião Entidades - 3.b

        /// <summary>Construtor: cria os controlos desenhados no Designer (InitializeComponent).</summary>
        public EntitiesForm()
        {
            InitializeComponent();
        }

        /// <summary>Ao abrir: cria o objeto de acesso à BD e põe o formulário no estado inicial (Guião Entidades - 3.c).</summary>
        private void EntitiesForm_Load(object sender, EventArgs e)
        {
            dbOperations = new DatabaseOperations();
            InitializeForm();
        }

        /// <summary>
        /// Estado inicial: botões Novo/Editar/Eliminar/Listar, caixas desativadas,
        /// ComboBox de países e grelha carregadas (Guião Entidades - 3.d).
        /// </summary>
        public void InitializeForm()
        {
            errorProvider.Clear();    // tira os ícones de erro que estiverem visíveis
            tsbNew.Visible = true;
            tsbEdit.Visible = true;
            tsbDelete.Visible = true;
            tsbList.Visible = true;
            tsbInsert.Visible = false;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = false;

            EnableInputs(false);
            txtEntityId.Enabled = false;
            dgvEntities.Enabled = true;

            // ComboBox: mostra o nome do país (DisplayMember), mas SelectedValue dá o código (ValueMember)
            cboCountries.ValueMember = "CountryId";
            cboCountries.DisplayMember = "CountryName";
            cboCountries.DataSource = dbOperations.ListCountries();

            RefreshEntitiesGrid();

            // Mostra nas caixas a entidade selecionada na grelha (a primeira, ao abrir)
            // Nota: o guião usa logo dgvEntities.SelectedRows[0], que dá erro (ArgumentOutOfRangeException)
            // se a tabela Entidades estiver vazia. Por isso, verifica-se primeiro se há linhas.
            if (dgvEntities.Rows.Count > 0)
                ShowSelectedEntity();
            else
                ClearInputs();
        }

        /// <summary>
        /// Enche a grelha com as entidades, mostrando o nome do país em vez do código (Guião Entidades - 3.e).
        /// </summary>
        /// <remarks>
        /// A tabela Entidades só guarda o código do país (IdPaisEnt). O SELECT junta as tabelas Entidades
        /// e Paises, ligando a chave estrangeira IdPaisEnt à chave primária IdPais, e assim obtém NomePais.
        /// A ordem das colunas do SELECT é a ordem das colunas da grelha (Cells[0], Cells[1], ...).
        /// </remarks>
        private void RefreshEntitiesGrid()
        {
            string sql = "Select IdEnt, NomeEnt, EnderEnt, CPosEnt, TelefEnt, EmailEnt, " +
                         "NIFEnt, NomePais from Entidades, Paises where IdPaisEnt = IdPais " +
                         "order by 1";
            if (dbOperations.CreateEntitiesListing(sql))
                dgvEntities.DataSource = dbOperations.dsEntities.Tables[0];
            else
                MessageBox.Show("Não foi possível atualizar a lista de entidades", this.Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Evento CellClick: ao clicar numa linha da grelha, copia os dados dessa entidade para as caixas
        /// (Guião Entidades - 3.f). Usa-se CellClick e não CellContentClick, que só reage ao clicar no texto.
        /// </summary>
        private void dgvEntities_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex é -1 quando se clica no cabeçalho das colunas
            if (e.RowIndex >= 0)
                ShowSelectedEntity();
        }

        /// <summary>
        /// Copia para as caixas os valores da linha selecionada na grelha.
        /// </summary>
        private void ShowSelectedEntity()
        {
            // Linha selecionada; se ainda não houver nenhuma selecionada, usa a primeira
            DataGridViewRow row;
            if (dgvEntities.SelectedRows.Count > 0)
                row = dgvEntities.SelectedRows[0];
            else
                row = dgvEntities.Rows[0];
            txtEntityId.Text = row.Cells[0].Value.ToString();
            txtEntityName.Text = row.Cells[1].Value.ToString();
            txtAddress.Text = row.Cells[2].Value.ToString();
            mtxtPostalCode.Text = row.Cells[3].Value.ToString();
            txtPhone.Text = row.Cells[4].Value.ToString();
            txtEmail.Text = row.Cells[5].Value.ToString();
            txtNif.Text = row.Cells[6].Value.ToString();
            // A grelha tem o nome do país: FindStringExact procura esse texto na ComboBox e devolve a posição
            cboCountries.SelectedIndex = cboCountries.FindStringExact(row.Cells[7].Value.ToString());
        }

        /// <summary>Ativa (true) ou desativa (false) as caixas, exceto a do código.</summary>
        private void EnableInputs(bool enabled)
        {
            txtEntityName.Enabled = enabled;
            txtAddress.Enabled = enabled;
            mtxtPostalCode.Enabled = enabled;
            txtPhone.Enabled = enabled;
            txtNif.Enabled = enabled;
            txtEmail.Enabled = enabled;
            cboCountries.Enabled = enabled;
        }

        /// <summary>Apaga o conteúdo de todas as caixas.</summary>
        private void ClearInputs()
        {
            txtEntityId.ResetText();
            txtEntityName.ResetText();
            txtAddress.ResetText();
            mtxtPostalCode.ResetText();
            txtPhone.ResetText();
            txtNif.ResetText();
            txtEmail.ResetText();
            cboCountries.SelectedIndex = -1;   // -1 = nenhum país escolhido
        }

        /// <summary>
        /// Verifica se as caixas estão bem preenchidas. Se encontrar um erro, mostra a mensagem,
        /// põe o cursor na caixa errada e devolve false. Usado pelos botões Inserir e Atualizar.
        /// </summary>
        /// <returns>true se todos os dados são válidos.</returns>
        private bool ValidateInputs()
        {
            errorProvider.Clear();
            // O código, o nome, o endereço, o NIF e o e-mail são validados na classe Entity (ver ReadEntity).
            // Numa MaskedTextBox, Text nunca fica vazio (tem o hífen da máscara):
            // MaskCompleted indica se todos os algarismos obrigatórios foram escritos.
            if (!mtxtPostalCode.MaskCompleted)
                return ShowError("Escreva o código postal completo (0000-000)", mtxtPostalCode);
            if (txtPhone.Text == "")
                return ShowError("Escreva o telefone da entidade", txtPhone);
            if (cboCountries.SelectedIndex == -1)
                return ShowError("Selecione o país da entidade", cboCountries);
            return true;
        }

        /// <summary>Verifica se um texto só tem algarismos (0 a 9).</summary>
        private bool IsDigitsOnly(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Cria um objeto Entity com os valores das caixas, ou devolve null se algum for inválido.
        /// As propriedades da classe Entity lançam uma ArgumentException quando um valor não serve
        /// (ex.: NIF sem 9 algarismos, e-mail sem @). Módulo 17B.
        /// </summary>
        private Entity ReadEntity()
        {
            Entity entity = new Entity();
            Control currentField = txtEntityId;   // a caixa que está a ser lida (para o ícone e o cursor)
            try
            {
                entity.EntityId = txtEntityId.Text;
                currentField = txtEntityName;
                entity.EntityName = txtEntityName.Text;
                currentField = txtAddress;
                entity.Address = txtAddress.Text;
                currentField = txtNif;
                entity.Nif = txtNif.Text;
                currentField = txtEmail;
                entity.Email = txtEmail.Text;
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message, currentField);
                return null;
            }
            entity.PostalCode = mtxtPostalCode.Text;
            entity.Phone = txtPhone.Text;
            entity.CountryId = cboCountries.SelectedValue.ToString();  // grava o código do país, não o nome
            return entity;
        }

        /// <summary>Botão Novo: limpa e ativa as caixas para escrever uma entidade nova.</summary>
        private void tsbNew_Click(object sender, EventArgs e)
        {
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbList.Visible = false;
            tsbInsert.Visible = true;
            tsbUpdate.Visible = false;
            tsbCancel.Visible = true;

            dgvEntities.Enabled = false;     // evita mudar de linha a meio da inserção
            ClearInputs();
            EnableInputs(true);
            txtEntityId.Enabled = true;
            txtEntityId.Focus();
        }

        /// <summary>Botão Inserir: valida e grava a entidade nova.</summary>
        private void tsbInsert_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                Entity entity = ReadEntity();
                if (entity != null)       // null = havia um erro, que já foi mostrado
                {
                    ShowResult(dbOperations.InsertEntity(entity));
                    InitializeForm();
                }
            }
        }

        /// <summary>Botão Editar: ativa as caixas, exceto o código (chave primária).</summary>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (txtEntityId.Text == "")
            {
                ShowError("Selecione a entidade a editar", dgvEntities);
                return;
            }
            tsbNew.Visible = false;
            tsbEdit.Visible = false;
            tsbDelete.Visible = false;
            tsbList.Visible = false;
            tsbInsert.Visible = false;
            tsbUpdate.Visible = true;
            tsbCancel.Visible = true;

            dgvEntities.Enabled = false;
            EnableInputs(true);
            txtEntityName.Focus();
        }

        /// <summary>Botão Atualizar: valida e grava as alterações.</summary>
        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                Entity entity = ReadEntity();
                if (entity != null)       // null = havia um erro, que já foi mostrado
                {
                    ShowResult(dbOperations.UpdateEntity(entity));
                    InitializeForm();
                }
            }
        }

        /// <summary>Botão Eliminar: pede confirmação e elimina a entidade selecionada.</summary>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (txtEntityId.Text == "")
                ShowError("Selecione o registo a eliminar", dgvEntities);
            else
            {
                DialogResult answer = MessageBox.Show("Tem a certeza que pretende eliminar?" +
                    "\nCódigo: " + txtEntityId.Text + "\nNome: " + txtEntityName.Text,
                    this.Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (answer == DialogResult.OK)
                {
                    Entity entity = new Entity();
                    entity.EntityId = txtEntityId.Text;
                    ShowResult(dbOperations.DeleteEntity(entity));
                    InitializeForm();
                }
            }
        }

        /// <summary>Botão Cancelar: volta ao estado inicial sem gravar.</summary>
        private void tsbCancel_Click(object sender, EventArgs e)
        {
            InitializeForm();
        }

        /// <summary>
        /// Botão Listar: abre a listagem de entidades com filtros.
        /// Nota: o guião abre o frmListarPaises (gralha de copiar/colar); o correto é a listagem de entidades.
        /// </summary>
        private void tsbList_Click(object sender, EventArgs e)
        {
            EntityListForm form = new EntityListForm();
            form.Show();
        }

        /// <summary>Mostra a mensagem devolvida pela DatabaseOperations, com o ícone de erro ou de informação.</summary>
        private void ShowResult(string outcome)
        {
            if (outcome.StartsWith("Erro"))
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(outcome, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Mostra uma mensagem de erro e põe o cursor no controlo indicado.
        /// Devolve sempre false, para se poder escrever "return ShowError(...);" na validação.
        /// </summary>
        private bool ShowError(string message, Control control)
        {
            errorProvider.Clear();                     // só fica o ícone do erro atual
            errorProvider.SetError(control, message);  // ícone vermelho ao lado do campo errado
            MessageBox.Show(message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            control.Focus();
            return false;
        }
    }
}
