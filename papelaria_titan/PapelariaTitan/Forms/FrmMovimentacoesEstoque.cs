
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmMovimentacoesEstoque : Form
    {
        private ComboBox cmbProduto;
        private ComboBox cmbUsuario;
        private NumericUpDown numQuantidade;
        private ComboBox cmbTipo;
        private TextBox txtMotivo;
        private Button btnRegistrar;
        private Button btnAtualizar;
        private DataGridView dgvHistorico;

        public FrmMovimentacoesEstoque()
        {
            InitializeComponent();

            CarregarProdutos();
            CarregarUsuarios();
            CarregarHistorico();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Movimentações de Estoque";
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label lblTitulo = new Label();
            lblTitulo.Text = "MOVIMENTAÇÕES DE ESTOQUE";
            lblTitulo.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(25, 55, 100);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(30, 20);
            this.Controls.Add(lblTitulo);

            // PRODUTO
            CriarLabel("Produto:", 40, 80);

            cmbProduto = new ComboBox();
            cmbProduto.Location = new Point(220, 75);
            cmbProduto.Size = new Size(400, 30);
            cmbProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "IdProduto";
            this.Controls.Add(cmbProduto);

            // USUARIO
            CriarLabel("Usuário responsável:", 40, 125);

            cmbUsuario = new ComboBox();
            cmbUsuario.Location = new Point(220, 120);
            cmbUsuario.Size = new Size(400, 30);
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.DisplayMember = "Nome";
            cmbUsuario.ValueMember = "IdUsuario";
            this.Controls.Add(cmbUsuario);

            // TIPO
            CriarLabel("Tipo:", 40, 170);

            cmbTipo = new ComboBox();
            cmbTipo.Location = new Point(220, 165);
            cmbTipo.Size = new Size(400, 30);
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbTipo.Items.AddRange(new object[]
            {
                "Entrada",
                "Saida",
                "Ajuste"
            });

            cmbTipo.SelectedIndex = 0;
            this.Controls.Add(cmbTipo);

            // QUANTIDADE
            CriarLabel("Quantidade:", 40, 215);

            numQuantidade = CriarNumero(
                220, 210, 1, 1000000);

            // MOTIVO
            CriarLabel("Motivo:", 40, 260);

            txtMotivo = new TextBox();
            txtMotivo.Location = new Point(220, 255);
            txtMotivo.Size = new Size(400, 55);
            txtMotivo.Multiline = true;
            this.Controls.Add(txtMotivo);

            // BOTAO REGISTRAR
            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Movimentação";
            btnRegistrar.Location = new Point(220, 325);
            btnRegistrar.Size = new Size(240, 40);
            btnRegistrar.BackColor = Color.FromArgb(25, 55, 100);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Font = new Font(
                "Arial", 10, FontStyle.Bold);
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.Click += BtnRegistrar_Click;
            this.Controls.Add(btnRegistrar);

            // TITULO DO HISTORICO
            Label lblHistorico = new Label();
            lblHistorico.Text = "HISTÓRICO DE MOVIMENTAÇÕES";
            lblHistorico.Font = new Font(
                "Arial", 15, FontStyle.Bold);
            lblHistorico.ForeColor = Color.FromArgb(25, 55, 100);
            lblHistorico.AutoSize = true;
            lblHistorico.Location = new Point(30, 395);
            this.Controls.Add(lblHistorico);

            // BOTAO ATUALIZAR
            btnAtualizar = new Button();
            btnAtualizar.Text = "Atualizar Histórico";
            btnAtualizar.Location = new Point(850, 390);
            btnAtualizar.Size = new Size(190, 35);
            btnAtualizar.Click += BtnAtualizar_Click;
            this.Controls.Add(btnAtualizar);

            // TABELA DO HISTORICO
            dgvHistorico = new DataGridView();
            dgvHistorico.Location = new Point(30, 440);
            dgvHistorico.Size = new Size(1010, 280);

            dgvHistorico.ReadOnly = true;
            dgvHistorico.AllowUserToAddRows = false;
            dgvHistorico.AllowUserToDeleteRows = false;

            dgvHistorico.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorico.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorico.MultiSelect = false;
            dgvHistorico.BackgroundColor = Color.White;
            dgvHistorico.RowHeadersVisible = false;

            this.Controls.Add(dgvHistorico);
        }

        // CRIAR LABEL
        private void CriarLabel(string texto, int x, int y)
        {
            Label label = new Label();

            label.Text = texto;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font(
                "Arial", 10, FontStyle.Bold);

            this.Controls.Add(label);
        }

        // CRIAR CAMPO NUMERICO
        private NumericUpDown CriarNumero(
            int x, int y, int minimo, int maximo)
        {
            NumericUpDown numero = new NumericUpDown();

            numero.Location = new Point(x, y);
            numero.Size = new Size(400, 30);
            numero.Minimum = minimo;
            numero.Maximum = maximo;

            this.Controls.Add(numero);

            return numero;
        }

        // CARREGAR PRODUTOS
        private void CarregarProdutos()
        {
            try
            {
                ProdutoDAO dao = new ProdutoDAO();

                cmbProduto.DataSource = dao.ListarAtivos();
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "IdProduto";
                cmbProduto.SelectedIndex = -1;
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar produtos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CARREGAR USUARIOS
        private void CarregarUsuarios()
        {
            try
            {
                UsuarioDAO dao = new UsuarioDAO();

                cmbUsuario.DataSource = dao.ListarAtivos();
                cmbUsuario.DisplayMember = "Nome";
                cmbUsuario.ValueMember = "IdUsuario";
                cmbUsuario.SelectedIndex = -1;
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar usuários",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CARREGAR HISTORICO
        private void CarregarHistorico()
        {
            try
            {
                MovimentacaoEstoqueDAO dao =
                    new MovimentacaoEstoqueDAO();

                dgvHistorico.DataSource = null;
                dgvHistorico.DataSource = dao.Listar();

                if (dgvHistorico.Columns.Count == 0)
                    return;

                if (dgvHistorico.Columns.Contains("IdMovimentacao"))
                    dgvHistorico.Columns["IdMovimentacao"].HeaderText = "Código";

                if (dgvHistorico.Columns.Contains("IdProduto"))
                    dgvHistorico.Columns["IdProduto"].Visible = false;

                if (dgvHistorico.Columns.Contains("IdUsuario"))
                    dgvHistorico.Columns["IdUsuario"].Visible = false;

                if (dgvHistorico.Columns.Contains("NomeProduto"))
                    dgvHistorico.Columns["NomeProduto"].HeaderText = "Produto";

                if (dgvHistorico.Columns.Contains("NomeUsuario"))
                    dgvHistorico.Columns["NomeUsuario"].HeaderText = "Responsável";

                if (dgvHistorico.Columns.Contains("Tipo"))
                    dgvHistorico.Columns["Tipo"].HeaderText = "Tipo";

                if (dgvHistorico.Columns.Contains("Quantidade"))
                    dgvHistorico.Columns["Quantidade"].HeaderText = "Quantidade";

                if (dgvHistorico.Columns.Contains("Motivo"))
                    dgvHistorico.Columns["Motivo"].HeaderText = "Motivo";

                if (dgvHistorico.Columns.Contains("DataMovimentacao"))
                {
                    dgvHistorico.Columns["DataMovimentacao"].HeaderText = "Data";

                    dgvHistorico.Columns["DataMovimentacao"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.ToString(),
                    "Erro ao carregar histórico",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // BOTAO ATUALIZAR HISTORICO
        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarHistorico();
        }

        // REGISTRAR MOVIMENTACAO
        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (cmbUsuario.SelectedValue == null)
            {
                MessageBox.Show("Selecione o usuário responsável.");
                return;
            }

            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Selecione o tipo de movimentação.");
                return;
            }

            try
            {
                MovimentacaoEstoque movimentacao =
                    new MovimentacaoEstoque();

                movimentacao.IdProduto =
                    Convert.ToInt32(cmbProduto.SelectedValue);

                movimentacao.IdUsuario =
                    Convert.ToInt32(cmbUsuario.SelectedValue);

                movimentacao.Tipo =
                    cmbTipo.SelectedItem.ToString();

                movimentacao.Quantidade =
                    (int)numQuantidade.Value;

                movimentacao.Motivo =
                    txtMotivo.Text.Trim();

                MovimentacaoEstoqueDAO dao =
                    new MovimentacaoEstoqueDAO();

                if (dao.Registrar(movimentacao))
                {
                    MessageBox.Show(
                        "Movimentação registrada com sucesso!",
                        "Papelaria Titan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    cmbProduto.SelectedIndex = -1;
                    cmbUsuario.SelectedIndex = -1;
                    numQuantidade.Value = 1;
                    txtMotivo.Clear();
                    cmbTipo.SelectedIndex = 0;

                    CarregarHistorico();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro na movimentação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
