
using System;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmCategorias : Form
    {
        private TextBox txtNome;
        private TextBox txtDescricao;
        private DataGridView dgvCategorias;

        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnLimpar;

        private int idCategoriaSelecionada = 0;

        public FrmCategorias()
        {
            InitializeComponent();
            CarregarCategorias();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Categorias";
            this.Size = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE CATEGORIAS";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(30, 25);

            Label lblNome = new Label();
            lblNome.Text = "Nome:";
            lblNome.Location = new Point(30, 90);
            lblNome.AutoSize = true;

            txtNome = new TextBox();
            txtNome.Location = new Point(30, 115);
            txtNome.Size = new Size(350, 25);

            Label lblDescricao = new Label();
            lblDescricao.Text = "Descrição:";
            lblDescricao.Location = new Point(420, 90);
            lblDescricao.AutoSize = true;

            txtDescricao = new TextBox();
            txtDescricao.Location = new Point(420, 115);
            txtDescricao.Size = new Size(350, 25);

            btnSalvar = CriarBotao("SALVAR", 30, 165);
            btnEditar = CriarBotao("EDITAR", 190, 165);
            btnExcluir = CriarBotao("EXCLUIR", 350, 165);
            btnLimpar = CriarBotao("LIMPAR", 510, 165);

            btnSalvar.Click += BtnSalvar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (sender, e) => LimparCampos();

            dgvCategorias = new DataGridView();
            dgvCategorias.Location = new Point(30, 230);
            dgvCategorias.Size = new Size(740, 290);
            dgvCategorias.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.RowHeadersVisible = false;

            dgvCategorias.SelectionChanged +=
                DgvCategorias_SelectionChanged;

            this.Controls.Add(titulo);
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
            this.Controls.Add(lblDescricao);
            this.Controls.Add(txtDescricao);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnExcluir);
            this.Controls.Add(btnLimpar);
            this.Controls.Add(dgvCategorias);
        }

        private Button CriarBotao(string texto, int x, int y)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Location = new Point(x, y);
            botao.Size = new Size(140, 40);
            botao.BackColor = Color.RoyalBlue;
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.Cursor = Cursors.Hand;

            return botao;
        }

        // LISTAR CATEGORIAS
        private void CarregarCategorias()
        {
            try
            {
                CategoriaDAO dao = new CategoriaDAO();

                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = dao.Listar();

                dgvCategorias.ClearSelection();
                idCategoriaSelecionada = 0;
                txtNome.Clear();
                txtDescricao.Clear();
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar categorias",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CADASTRAR CATEGORIA
        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome da categoria.");
                return;
            }

            try
            {
                Categoria categoria = new Categoria
                {
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim()
                };

                CategoriaDAO dao = new CategoriaDAO();

                if (dao.Cadastrar(categoria))
                {
                    MessageBox.Show("Categoria cadastrada com sucesso!");
                    CarregarCategorias();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao cadastrar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // EDITAR CATEGORIA
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSelecionada == 0)
            {
                MessageBox.Show("Selecione uma categoria na tabela.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome da categoria.");
                return;
            }

            try
            {
                Categoria categoria = new Categoria
                {
                    IdCategoria = idCategoriaSelecionada,
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim()
                };

                CategoriaDAO dao = new CategoriaDAO();

                if (dao.Atualizar(categoria))
                {
                    MessageBox.Show("Categoria atualizada com sucesso!");
                    CarregarCategorias();
                }
                else
                {
                    MessageBox.Show("Nenhuma categoria foi atualizada.");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao editar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // EXCLUIR CATEGORIA
        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idCategoriaSelecionada == 0)
            {
                MessageBox.Show("Selecione uma categoria na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir esta categoria?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    CategoriaDAO dao = new CategoriaDAO();

                    if (dao.Excluir(idCategoriaSelecionada))
                    {
                        MessageBox.Show("Categoria excluída com sucesso!");
                        CarregarCategorias();
                    }
                    else
                    {
                        MessageBox.Show("Nenhuma categoria foi excluída.");
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show(
                        erro.Message,
                        "Erro ao excluir",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // SELECIONAR CATEGORIA NA TABELA
        private void DgvCategorias_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null ||
                dgvCategorias.CurrentRow.IsNewRow)
            {
                return;
            }

            DataGridViewRow linha = dgvCategorias.CurrentRow;

            if (linha.Cells["IdCategoria"].Value == null)
                return;

            idCategoriaSelecionada = Convert.ToInt32(
                linha.Cells["IdCategoria"].Value
            );

            txtNome.Text =
                linha.Cells["Nome"].Value?.ToString() ?? "";

            txtDescricao.Text =
                linha.Cells["Descricao"].Value?.ToString() ?? "";
        }

        // LIMPAR CAMPOS
        private void LimparCampos()
        {
            txtNome.Clear();
            txtDescricao.Clear();

            idCategoriaSelecionada = 0;

            dgvCategorias.ClearSelection();
            dgvCategorias.CurrentCell = null;
        }
    }
}
