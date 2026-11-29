
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmClientes : Form
    {
        private TextBox txtNome;
        private TextBox txtCPF;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private TextBox txtEndereco;
        private TextBox txtPesquisa;

        private DataGridView dgvClientes;

        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnPesquisar;
        private Button btnMostrarTodos;

        private int idClienteSelecionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
            CarregarClientes();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Clientes";
            this.Size = new Size(1000, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE CLIENTES";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.Location = new Point(30, 20);
            titulo.AutoSize = true;
            this.Controls.Add(titulo);

            int y = 80;

            AdicionarLabel("Nome:", 30, y);
            txtNome = AdicionarTextBox(150, y, 300);

            y += 45;
            AdicionarLabel("CPF:", 30, y);
            txtCPF = AdicionarTextBox(150, y, 200);

            y += 45;
            AdicionarLabel("Telefone:", 30, y);
            txtTelefone = AdicionarTextBox(150, y, 200);

            y += 45;
            AdicionarLabel("E-mail:", 30, y);
            txtEmail = AdicionarTextBox(150, y, 300);

            y += 45;
            AdicionarLabel("Endereço:", 30, y);
            txtEndereco = AdicionarTextBox(150, y, 400);

            // BOTÕES DE CADASTRO
            y += 60;

            btnSalvar = CriarBotao("Salvar", 30, y);
            btnEditar = CriarBotao("Editar", 150, y);
            btnExcluir = CriarBotao("Excluir", 270, y);
            btnLimpar = CriarBotao("Limpar", 390, y);

            btnSalvar.Click += BtnSalvar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += BtnLimpar_Click;

            // PESQUISA
            Label lblPesquisa = new Label();
            lblPesquisa.Text = "Pesquisar por nome ou CPF:";
            lblPesquisa.Location = new Point(30, 390);
            lblPesquisa.AutoSize = true;
            lblPesquisa.Font = new Font("Arial", 10);
            this.Controls.Add(lblPesquisa);

            txtPesquisa = AdicionarTextBox(30, 415, 300);

            btnPesquisar = CriarBotao("Pesquisar", 350, 410);
            btnPesquisar.Click += (sender, e) => PesquisarClientes();

            btnMostrarTodos = CriarBotao("Mostrar Todos", 470, 410);
            btnMostrarTodos.Click += (sender, e) =>
            {
                txtPesquisa.Clear();
                CarregarClientes();
            };

            txtPesquisa.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    PesquisarClientes();
                    e.SuppressKeyPress = true;
                }
            };

            // TABELA
            dgvClientes = new DataGridView();
            dgvClientes.Location = new Point(30, 470);
            dgvClientes.Size = new Size(920, 230);
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.RowHeadersVisible = false;

            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;

            this.Controls.Add(dgvClientes);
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
            botao.Cursor = Cursors.Hand;
            this.Controls.Add(botao);
            return botao;
        }

        // CARREGAR CLIENTES
        private void CarregarClientes()
        {
            try
            {
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = new ClienteDAO().Listar();

                dgvClientes.ClearSelection();
                dgvClientes.CurrentCell = null;
                idClienteSelecionado = 0;
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PESQUISAR CLIENTES POR NOME OU CPF
        private void PesquisarClientes()
        {
            try
            {
                string pesquisa = txtPesquisa.Text.Trim();

                if (string.IsNullOrWhiteSpace(pesquisa))
                {
                    MessageBox.Show("Digite um nome ou CPF para pesquisar.");
                    return;
                }

                var clientes = new ClienteDAO().Listar()
                    .Where(c =>
                        (!string.IsNullOrEmpty(c.Nome) &&
                         c.Nome.IndexOf(
                             pesquisa,
                             StringComparison.OrdinalIgnoreCase) >= 0)
                        ||
                        (!string.IsNullOrEmpty(c.CPF) &&
                         c.CPF.IndexOf(
                             pesquisa,
                             StringComparison.OrdinalIgnoreCase) >= 0))
                    .ToList();

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = clientes;

                dgvClientes.ClearSelection();
                dgvClientes.CurrentCell = null;
                idClienteSelecionado = 0;

                if (clientes.Count == 0)
                {
                    MessageBox.Show(
                        "Nenhum cliente foi encontrado.",
                        "Pesquisa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao pesquisar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CADASTRAR
        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do cliente.");
                return;
            }

            try
            {
                Cliente cliente = new Cliente
                {
                    Nome = txtNome.Text.Trim(),
                    CPF = txtCPF.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim()
                };

                if (new ClienteDAO().Cadastrar(cliente))
                {
                    MessageBox.Show("Cliente cadastrado com sucesso!");
                    CarregarClientes();
                    LimparCampos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao cadastrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // EDITAR
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela.");
                return;
            }

            try
            {
                Cliente cliente = new Cliente
                {
                    IdCliente = idClienteSelecionado,
                    Nome = txtNome.Text.Trim(),
                    CPF = txtCPF.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim()
                };

                if (new ClienteDAO().Atualizar(cliente))
                {
                    MessageBox.Show("Cliente atualizado com sucesso!");
                    CarregarClientes();
                    LimparCampos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao editar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // EXCLUIR
        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este cliente?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    if (new ClienteDAO().Excluir(idClienteSelecionado))
                    {
                        MessageBox.Show("Cliente excluído com sucesso!");
                        CarregarClientes();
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

        // SELECIONAR CLIENTE
        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null ||
                dgvClientes.CurrentRow.DataBoundItem == null)
                return;

            Cliente cliente =
                dgvClientes.CurrentRow.DataBoundItem as Cliente;

            if (cliente == null)
                return;

            idClienteSelecionado = cliente.IdCliente;
            txtNome.Text = cliente.Nome;
            txtCPF.Text = cliente.CPF;
            txtTelefone.Text = cliente.Telefone;
            txtEmail.Text = cliente.Email;
            txtEndereco.Text = cliente.Endereco;
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // LIMPAR CAMPOS
        private void LimparCampos()
        {
            idClienteSelecionado = 0;

            txtNome.Clear();
            txtCPF.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();

            dgvClientes.ClearSelection();
            dgvClientes.CurrentCell = null;
        }
    }
}
