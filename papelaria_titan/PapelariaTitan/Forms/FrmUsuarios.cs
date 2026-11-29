
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmUsuarios : Form
    {
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private ComboBox cmbNivel;
        private ComboBox cmbStatus;
        private DataGridView dgvUsuarios;

        private Button btnCadastrar;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnListar;

        private int idSelecionado = 0;

        private readonly UsuarioDAO usuarioDAO = new UsuarioDAO();

        public FrmUsuarios()
        {
            InitializeComponent();
            CarregarUsuarios();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Gerenciamento de Usuários";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Label titulo = new Label
            {
                Text = "GERENCIAMENTO DE USUÁRIOS",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 100),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblNome = new Label
            {
                Text = "Nome:",
                Location = new Point(30, 85),
                AutoSize = true
            };

            txtNome = new TextBox
            {
                Location = new Point(30, 110),
                Width = 280
            };

            Label lblEmail = new Label
            {
                Text = "E-mail:",
                Location = new Point(330, 85),
                AutoSize = true
            };

            txtEmail = new TextBox
            {
                Location = new Point(330, 110),
                Width = 280
            };

            Label lblSenha = new Label
            {
                Text = "Senha:",
                Location = new Point(630, 85),
                AutoSize = true
            };

            txtSenha = new TextBox
            {
                Location = new Point(630, 110),
                Width = 280,
                UseSystemPasswordChar = true
            };

            Label lblNivel = new Label
            {
                Text = "Nível de acesso:",
                Location = new Point(30, 155),
                AutoSize = true
            };

            cmbNivel = new ComboBox
            {
                Location = new Point(30, 180),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbNivel.Items.Add("Administrador");
            cmbNivel.Items.Add("Operador");
            cmbNivel.SelectedIndex = 1;

            Label lblStatus = new Label
            {
                Text = "Status:",
                Location = new Point(330, 155),
                AutoSize = true
            };

            cmbStatus = new ComboBox
            {
                Location = new Point(330, 180),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbStatus.Items.Add("Ativo");
            cmbStatus.Items.Add("Inativo");
            cmbStatus.SelectedIndex = 0;

            btnCadastrar = CriarBotao(
                "Cadastrar", 630, 175, Color.FromArgb(22, 163, 74));

            btnAtualizar = CriarBotao(
                "Atualizar", 780, 175, Color.FromArgb(37, 99, 235));

            btnExcluir = CriarBotao(
                "Desativar", 630, 225, Color.FromArgb(220, 70, 70));

            btnLimpar = CriarBotao(
                "Limpar", 780, 225, Color.FromArgb(100, 116, 139));

            btnListar = CriarBotao(
                "Atualizar lista", 30, 225, Color.FromArgb(25, 55, 100));

            btnCadastrar.Click += BtnCadastrar_Click;
            btnAtualizar.Click += BtnAtualizar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            btnListar.Click += (s, e) => CarregarUsuarios();

            dgvUsuarios = new DataGridView
            {
                Location = new Point(30, 300),
                Size = new Size(880, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };

            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            this.Controls.AddRange(new Control[]
            {
                titulo,
                lblNome, txtNome,
                lblEmail, txtEmail,
                lblSenha, txtSenha,
                lblNivel, cmbNivel,
                lblStatus, cmbStatus,
                btnCadastrar, btnAtualizar,
                btnExcluir, btnLimpar, btnListar,
                dgvUsuarios
            });
        }

        private Button CriarBotao(
            string texto, int x, int y, Color cor)
        {
            return new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(130, 38),
                BackColor = cor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        // CARREGAR USUARIOS
        private void CarregarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = usuarioDAO.Listar();

                if (dgvUsuarios.Columns["SenhaHash"] != null)
                    dgvUsuarios.Columns.Remove("SenhaHash");

                if (dgvUsuarios.Columns["IdUsuario"] != null)
                    dgvUsuarios.Columns["IdUsuario"].HeaderText = "ID";

                if (dgvUsuarios.Columns["Nome"] != null)
                    dgvUsuarios.Columns["Nome"].HeaderText = "Nome";

                if (dgvUsuarios.Columns["Email"] != null)
                    dgvUsuarios.Columns["Email"].HeaderText = "E-mail";

                if (dgvUsuarios.Columns["NivelAcesso"] != null)
                    dgvUsuarios.Columns["NivelAcesso"].HeaderText = "Nível de acesso";

                if (dgvUsuarios.Columns["Status"] != null)
                    dgvUsuarios.Columns["Status"].HeaderText = "Status";

                if (dgvUsuarios.Columns["DataCadastro"] != null)
                    dgvUsuarios.Columns["DataCadastro"].HeaderText = "Data de cadastro";
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao carregar usuários");
            }
        }

        // CADASTRAR USUARIO
        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha nome, e-mail e senha.");
                return;
            }

            if (!txtEmail.Text.Contains("@") ||
                !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Informe um e-mail válido.");
                return;
            }

            try
            {
                Usuario usuario = new Usuario
                {
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    SenhaHash = txtSenha.Text,
                    NivelAcesso = cmbNivel.Text,
                    Status = cmbStatus.Text
                };

                usuarioDAO.Cadastrar(usuario);

                MessageBox.Show("Usuário cadastrado com sucesso!");

                LimparCampos();
                CarregarUsuarios();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao cadastrar usuário");
            }
        }

        // SELECIONAR USUARIO
        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow linha = dgvUsuarios.Rows[e.RowIndex];

            idSelecionado = Convert.ToInt32(linha.Cells["IdUsuario"].Value);

            txtNome.Text = linha.Cells["Nome"].Value?.ToString();
            txtEmail.Text = linha.Cells["Email"].Value?.ToString();

            cmbNivel.Text = linha.Cells["NivelAcesso"].Value?.ToString();
            cmbStatus.Text = linha.Cells["Status"].Value?.ToString();

            // A senha nunca é carregada do banco para o formulário.
            txtSenha.Clear();
        }

        // ATUALIZAR USUARIO
        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário na tabela.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Preencha nome e e-mail.");
                return;
            }

            try
            {
                Usuario usuario = new Usuario
                {
                    IdUsuario = idSelecionado,
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    SenhaHash = txtSenha.Text,
                    NivelAcesso = cmbNivel.Text,
                    Status = cmbStatus.Text
                };

                usuarioDAO.Atualizar(usuario);

                MessageBox.Show("Usuário atualizado com sucesso!");

                LimparCampos();
                CarregarUsuarios();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao atualizar usuário");
            }
        }

        // DESATIVAR USUARIO
        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente desativar este usuário?",
                "Confirmar desativação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                usuarioDAO.Excluir(idSelecionado);

                MessageBox.Show("Usuário desativado com sucesso!");

                LimparCampos();
                CarregarUsuarios();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao desativar usuário");
            }
        }

        // LIMPAR CAMPOS
        private void LimparCampos()
        {
            idSelecionado = 0;

            txtNome.Clear();
            txtEmail.Clear();
            txtSenha.Clear();

            cmbNivel.SelectedIndex = 1;
            cmbStatus.SelectedIndex = 0;

            dgvUsuarios.ClearSelection();
        }
    }
}
