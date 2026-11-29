
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmFornecedores : Form
    {
        private TextBox txtNome;
        private TextBox txtDocumento;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private TextBox txtEndereco;

        private ComboBox cmbStatus;

        private DataGridView dgvFornecedores;

        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnLimpar;

        private int idFornecedorSelecionado = 0;

        public FrmFornecedores()
        {
            InitializeComponent();
            CarregarFornecedores();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Fornecedores";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE FORNECEDORES";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.Location = new Point(30, 20);
            titulo.AutoSize = true;
            this.Controls.Add(titulo);

            int y = 80;

            AdicionarLabel("Nome:", 30, y);
            txtNome = AdicionarTextBox(150, y, 350);

            y += 45;
            AdicionarLabel("Documento:", 30, y);
            txtDocumento = AdicionarTextBox(150, y, 220);

            y += 45;
            AdicionarLabel("Telefone:", 30, y);
            txtTelefone = AdicionarTextBox(150, y, 220);

            y += 45;
            AdicionarLabel("E-mail:", 30, y);
            txtEmail = AdicionarTextBox(150, y, 350);

            y += 45;
            AdicionarLabel("Endereço:", 30, y);
            txtEndereco = AdicionarTextBox(150, y, 450);

            y += 45;
            AdicionarLabel("Status:", 30, y);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(150, y);
            cmbStatus.Size = new Size(150, 25);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Ativo");
            cmbStatus.Items.Add("Inativo");
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            y += 55;

            btnSalvar = CriarBotao("Salvar", 30, y);
            btnEditar = CriarBotao("Editar", 150, y);
            btnExcluir = CriarBotao("Excluir", 270, y);
            btnLimpar = CriarBotao("Limpar", 390, y);

            btnSalvar.Click += BtnSalvar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += BtnLimpar_Click;

            dgvFornecedores = new DataGridView();
            dgvFornecedores.Location = new Point(30, 450);
            dgvFornecedores.Size = new Size(920, 190);
            dgvFornecedores.ReadOnly = true;
            dgvFornecedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFornecedores.MultiSelect = false;
            dgvFornecedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFornecedores.AllowUserToAddRows = false;
            dgvFornecedores.SelectionChanged += DgvFornecedores_SelectionChanged;

            this.Controls.Add(dgvFornecedores);
        }

        private void AdicionarLabel(string texto, int x, int y)
        {
            Label label = new Label();
            label.Text = texto;
            label.Location = new Point(x, y + 5);
            label.Size = new Size(110, 25);
            label.Font = new Font("Arial", 10);
            this.Controls.Add(label);
        }

        private TextBox AdicionarTextBox(int x, int y, int largura)
        {
            TextBox campo = new TextBox();
            campo.Location = new Point(x, y);
            campo.Size = new Size(largura, 25);
            this.Controls.Add(campo);
            return campo;
        }

        private Button CriarBotao(string texto, int x, int y)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Location = new Point(x, y);
            botao.Size = new Size(100, 35);
            botao.BackColor = Color.FromArgb(30, 60, 100);
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(botao);
            return botao;
        }

        private void CarregarFornecedores()
        {
            try
            {
                dgvFornecedores.DataSource = null;
                dgvFornecedores.DataSource = new FornecedorDAO().Listar();

                dgvFornecedores.ClearSelection();
                idFornecedorSelecionado = 0;
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Informe o nome e o documento do fornecedor.");
                return;
            }

            try
            {
                Fornecedor fornecedor = new Fornecedor
                {
                    Nome = txtNome.Text.Trim(),
                    Documento = txtDocumento.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim(),
                    Status = cmbStatus.Text
                };

                if (new FornecedorDAO().Cadastrar(fornecedor))
                {
                    MessageBox.Show("Fornecedor cadastrado com sucesso!");
                    CarregarFornecedores();
                    LimparCampos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao cadastrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idFornecedorSelecionado == 0)
            {
                MessageBox.Show("Selecione um fornecedor na tabela.");
                return;
            }

            try
            {
                Fornecedor fornecedor = new Fornecedor
                {
                    IdFornecedor = idFornecedorSelecionado,
                    Nome = txtNome.Text.Trim(),
                    Documento = txtDocumento.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim(),
                    Status = cmbStatus.Text
                };

                if (new FornecedorDAO().Atualizar(fornecedor))
                {
                    MessageBox.Show("Fornecedor atualizado com sucesso!");
                    CarregarFornecedores();
                    LimparCampos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao editar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idFornecedorSelecionado == 0)
            {
                MessageBox.Show("Selecione um fornecedor na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este fornecedor?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    if (new FornecedorDAO().Excluir(idFornecedorSelecionado))
                    {
                        MessageBox.Show("Fornecedor excluído com sucesso!");
                        CarregarFornecedores();
                        LimparCampos();
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show(erro.Message, "Erro ao excluir",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvFornecedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFornecedores.CurrentRow == null ||
                dgvFornecedores.CurrentRow.DataBoundItem == null)
                return;

            Fornecedor fornecedor =
                dgvFornecedores.CurrentRow.DataBoundItem as Fornecedor;

            if (fornecedor == null)
                return;

            idFornecedorSelecionado = fornecedor.IdFornecedor;
            txtNome.Text = fornecedor.Nome;
            txtDocumento.Text = fornecedor.Documento;
            txtTelefone.Text = fornecedor.Telefone;
            txtEmail.Text = fornecedor.Email;
            txtEndereco.Text = fornecedor.Endereco;
            cmbStatus.Text = fornecedor.Status;
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            idFornecedorSelecionado = 0;

            txtNome.Clear();
            txtDocumento.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();

            cmbStatus.SelectedIndex = 0;

            dgvFornecedores.ClearSelection();
            dgvFornecedores.CurrentCell = null;
        }
    }
}
