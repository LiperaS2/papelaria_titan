
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;

namespace papelaria_titan.Forms
{
    public class FrmLogin : Form
    {
        private Label lblTitulo;
        private Label lblEmail;
        private Label lblSenha;

        private TextBox txtEmail;
        private TextBox txtSenha;

        private Button btnEntrar;
        private Button btnCadastrar;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(450, 400);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            lblTitulo = new Label();
            lblTitulo.Text = "PAPELARIA TITAN";
            lblTitulo.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(85, 35);

            lblEmail = new Label();
            lblEmail.Text = "E-mail:";
            lblEmail.Font = new Font("Arial", 11);
            lblEmail.Location = new Point(65, 115);
            lblEmail.AutoSize = true;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(65, 145);
            txtEmail.Size = new Size(300, 30);
            txtEmail.Font = new Font("Arial", 11);

            lblSenha = new Label();
            lblSenha.Text = "Senha:";
            lblSenha.Font = new Font("Arial", 11);
            lblSenha.Location = new Point(65, 190);
            lblSenha.AutoSize = true;

            txtSenha = new TextBox();
            txtSenha.Location = new Point(65, 220);
            txtSenha.Size = new Size(300, 30);
            txtSenha.Font = new Font("Arial", 11);
            txtSenha.PasswordChar = '*';

            btnEntrar = new Button();
            btnEntrar.Text = "ENTRAR";
            btnEntrar.Location = new Point(65, 280);
            btnEntrar.Size = new Size(140, 40);
            btnEntrar.BackColor = Color.RoyalBlue;
            btnEntrar.ForeColor = Color.White;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Click += BtnEntrar_Click;

            btnCadastrar = new Button();
            btnCadastrar.Text = "CADASTRAR";
            btnCadastrar.Location = new Point(225, 280);
            btnCadastrar.Size = new Size(140, 40);
            btnCadastrar.BackColor = Color.LightGray;
            btnCadastrar.FlatStyle = FlatStyle.Flat;

            btnCadastrar.Click += (sender, e) =>
            {
                FrmCadastroUsuario cadastro =
                    new FrmCadastroUsuario();

                cadastro.ShowDialog();
            };

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEntrar);
            this.Controls.Add(btnCadastrar);
        }

        // REALIZAR LOGIN
        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Informe o e-mail e a senha.");
                return;
            }

            try
            {
                UsuarioDAO dao = new UsuarioDAO();

                string email = txtEmail.Text.Trim();

                bool acesso = dao.ValidarLogin(
                    email,
                    txtSenha.Text
                );

                if (acesso)
                {
                    var usuario = dao.BuscarPorEmail(email);

                    if (usuario == null)
                    {
                        MessageBox.Show(
                            "Não foi possível identificar o usuário.",
                            "Erro",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    MessageBox.Show(
                        "Login realizado com sucesso!",
                        "Papelaria Titan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Envia o nível de acesso ao menu principal
                    FrmPrincipal principal =
                        new FrmPrincipal(usuario.NivelAcesso);

                    this.Hide();

                    principal.ShowDialog();

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "E-mail ou senha inválidos.",
                        "Acesso negado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro no login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
