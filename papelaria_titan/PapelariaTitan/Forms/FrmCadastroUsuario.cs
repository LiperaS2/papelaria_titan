
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmCadastroUsuario : Form
    {
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private ComboBox cmbNivel;

        public FrmCadastroUsuario()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Cadastro de Usuário";
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "CADASTRAR USUÁRIO";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(65, 25);

            Label lblNome = new Label();
            lblNome.Text = "Nome:";
            lblNome.Location = new Point(50, 90);
            lblNome.AutoSize = true;

            txtNome = new TextBox();
            txtNome.Location = new Point(50, 115);
            txtNome.Size = new Size(330, 25);

            Label lblEmail = new Label();
            lblEmail.Text = "E-mail:";
            lblEmail.Location = new Point(50, 155);
            lblEmail.AutoSize = true;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(50, 180);
            txtEmail.Size = new Size(330, 25);

            Label lblSenha = new Label();
            lblSenha.Text = "Senha:";
            lblSenha.Location = new Point(50, 220);
            lblSenha.AutoSize = true;

            txtSenha = new TextBox();
            txtSenha.Location = new Point(50, 245);
            txtSenha.Size = new Size(330, 25);
            txtSenha.PasswordChar = '*';

            Label lblNivel = new Label();
            lblNivel.Text = "Nível de acesso:";
            lblNivel.Location = new Point(50, 285);
            lblNivel.AutoSize = true;

            cmbNivel = new ComboBox();
            cmbNivel.Location = new Point(50, 310);
            cmbNivel.Size = new Size(330, 25);
            cmbNivel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNivel.Items.Add("Administrador");
            cmbNivel.Items.Add("Operador");
            cmbNivel.SelectedIndex = 1;

            Button btnSalvar = new Button();
            btnSalvar.Text = "SALVAR";
            btnSalvar.Location = new Point(50, 355);
            btnSalvar.Size = new Size(150, 35);
            btnSalvar.BackColor = Color.RoyalBlue;
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Click += BtnSalvar_Click;

            Button btnCancelar = new Button();
            btnCancelar.Text = "CANCELAR";
            btnCancelar.Location = new Point(230, 355);
            btnCancelar.Size = new Size(150, 35);
            btnCancelar.Click += (sender, e) => this.Close();

            this.Controls.Add(titulo);
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(lblNivel);
            this.Controls.Add(cmbNivel);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(btnCancelar);
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            try
            {
                Usuario usuario = new Usuario
                {
                    Nome = txtNome.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    SenhaHash = txtSenha.Text,
                    NivelAcesso = cmbNivel.SelectedItem.ToString(),
                    Status = "Ativo"
                };

                UsuarioDAO dao = new UsuarioDAO();

                if (dao.Cadastrar(usuario))
                {
                    MessageBox.Show("Usuário cadastrado com sucesso!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível cadastrar o usuário.");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro no cadastro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
