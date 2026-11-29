
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmProdutos : Form
    {
        private TextBox txtCodigo;
        private TextBox txtNome;
        private TextBox txtDescricao;
        private TextBox txtPrecoVenda;
        private TextBox txtPrecoCusto;
        private TextBox txtPesquisa;

        private ComboBox cmbCategoria;
        private ComboBox cmbStatus;
        private ComboBox cmbFiltroCategoria;

        private DataGridView dgvProdutos;

        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnPesquisar;
        private Button btnMostrarTodos;
        private Button btnFiltrar;

        private int idProdutoSelecionado = 0;

        public FrmProdutos()
        {
            InitializeComponent();
            CarregarCategorias();
            CarregarProdutos();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Produtos";
            this.Size = new Size(1050, 830);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "GERENCIAMENTO DE PRODUTOS";
            titulo.Font = new Font("Arial", 18, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(30, 20);

            Label lblCodigo = CriarLabel("Código:", 30, 75);
            txtCodigo = CriarTextBox(30, 100, 200);

            Label lblNome = CriarLabel("Nome:", 260, 75);
            txtNome = CriarTextBox(260, 100, 300);

            Label lblCategoria = CriarLabel("Categoria:", 590, 75);

            cmbCategoria = new ComboBox();
            cmbCategoria.Location = new Point(590, 100);
            cmbCategoria.Size = new Size(400, 30);
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblDescricao = CriarLabel("Descrição:", 30, 145);
            txtDescricao = CriarTextBox(30, 170, 960);

            Label lblPrecoVenda = CriarLabel("Preço de venda:", 30, 215);
            txtPrecoVenda = CriarTextBox(30, 240, 200);

            Label lblPrecoCusto = CriarLabel("Preço de custo:", 260, 215);
            txtPrecoCusto = CriarTextBox(260, 240, 200);

            Label lblStatus = CriarLabel("Status:", 490, 215);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(490, 240);
            cmbStatus.Size = new Size(200, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("Ativo");
            cmbStatus.Items.Add("Inativo");
            cmbStatus.SelectedIndex = 0;

            // BOTÕES DE CADASTRO
            btnSalvar = CriarBotao("SALVAR", 30, 300);
            btnEditar = CriarBotao("EDITAR", 190, 300);
            btnExcluir = CriarBotao("EXCLUIR", 350, 300);
            btnLimpar = CriarBotao("LIMPAR", 510, 300);

            btnSalvar.Click += BtnSalvar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (sender, e) => LimparCampos();

            // PESQUISA POR NOME OU CÓDIGO
            Label lblPesquisa = CriarLabel(
                "Pesquisar por nome ou código:", 30, 360);

            txtPesquisa = CriarTextBox(30, 385, 300);

            btnPesquisar = CriarBotao("PESQUISAR", 350, 380);
            btnPesquisar.Click += (sender, e) => PesquisarProdutos();

            txtPesquisa.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    PesquisarProdutos();
                    e.SuppressKeyPress = true;
                }
            };

            // FILTRO POR CATEGORIA
            Label lblFiltroCategoria = CriarLabel(
                "Filtrar produtos por categoria:", 30, 440);

            cmbFiltroCategoria = new ComboBox();
            cmbFiltroCategoria.Location = new Point(30, 465);
            cmbFiltroCategoria.Size = new Size(300, 30);
            cmbFiltroCategoria.DropDownStyle =
                ComboBoxStyle.DropDownList;

            btnFiltrar = CriarBotao("FILTRAR", 350, 460);
            btnFiltrar.Click += (sender, e) => FiltrarPorCategoria();

            btnMostrarTodos = CriarBotao("MOSTRAR TODOS", 510, 460);
            btnMostrarTodos.Click += (sender, e) =>
            {
                txtPesquisa.Clear();
                cmbFiltroCategoria.SelectedIndex = -1;
                CarregarProdutos();
            };

            // TABELA
            dgvProdutos = new DataGridView();
            dgvProdutos.Location = new Point(30, 525);
            dgvProdutos.Size = new Size(960, 220);
            dgvProdutos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.MultiSelect = false;
            dgvProdutos.ReadOnly = true;
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.RowHeadersVisible = false;

            dgvProdutos.SelectionChanged +=
                DgvProdutos_SelectionChanged;

            this.Controls.Add(titulo);
            this.Controls.Add(lblCodigo);
            this.Controls.Add(txtCodigo);
            this.Controls.Add(lblNome);
            this.Controls.Add(txtNome);
            this.Controls.Add(lblCategoria);
            this.Controls.Add(cmbCategoria);
            this.Controls.Add(lblDescricao);
            this.Controls.Add(txtDescricao);
            this.Controls.Add(lblPrecoVenda);
            this.Controls.Add(txtPrecoVenda);
            this.Controls.Add(lblPrecoCusto);
            this.Controls.Add(txtPrecoCusto);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnExcluir);
            this.Controls.Add(btnLimpar);
            this.Controls.Add(lblPesquisa);
            this.Controls.Add(txtPesquisa);
            this.Controls.Add(btnPesquisar);
            this.Controls.Add(lblFiltroCategoria);
            this.Controls.Add(cmbFiltroCategoria);
            this.Controls.Add(btnFiltrar);
            this.Controls.Add(btnMostrarTodos);
            this.Controls.Add(dgvProdutos);
        }

        private Label CriarLabel(string texto, int x, int y)
        {
            Label label = new Label();
            label.Text = texto;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Arial", 10);
            return label;
        }

        private TextBox CriarTextBox(int x, int y, int largura)
        {
            TextBox caixa = new TextBox();
            caixa.Location = new Point(x, y);
            caixa.Size = new Size(largura, 28);
            caixa.Font = new Font("Arial", 10);
            return caixa;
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

        // CARREGAR CATEGORIAS
        private void CarregarCategorias()
        {
            try
            {
                CategoriaDAO dao = new CategoriaDAO();

                var categorias = dao.Listar();

                cmbCategoria.DataSource = null;
                cmbCategoria.DataSource = categorias;
                cmbCategoria.DisplayMember = "Nome";
                cmbCategoria.ValueMember = "IdCategoria";
                cmbCategoria.SelectedIndex = -1;

                cmbFiltroCategoria.DataSource = null;
                cmbFiltroCategoria.DataSource = categorias.ToList();
                cmbFiltroCategoria.DisplayMember = "Nome";
                cmbFiltroCategoria.ValueMember = "IdCategoria";
                cmbFiltroCategoria.SelectedIndex = -1;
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

        // CARREGAR PRODUTOS
        private void CarregarProdutos()
        {
            try
            {
                ProdutoDAO dao = new ProdutoDAO();

                dgvProdutos.DataSource = null;
                dgvProdutos.DataSource = dao.Listar();

                dgvProdutos.ClearSelection();
                dgvProdutos.CurrentCell = null;

                idProdutoSelecionado = 0;
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar produtos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // FILTRAR POR CATEGORIA
        private void FiltrarPorCategoria()
        {
            try
            {
                if (cmbFiltroCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Selecione uma categoria.");
                    return;
                }

                int idCategoria = Convert.ToInt32(
                    cmbFiltroCategoria.SelectedValue);

                var produtos = new ProdutoDAO().Listar()
                    .Where(p => p.IdCategoria == idCategoria)
                    .ToList();

                dgvProdutos.DataSource = null;
                dgvProdutos.DataSource = produtos;

                dgvProdutos.ClearSelection();
                dgvProdutos.CurrentCell = null;
                idProdutoSelecionado = 0;

                if (produtos.Count == 0)
                {
                    MessageBox.Show(
                        "Nenhum produto encontrado nessa categoria.",
                        "Filtro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao filtrar produtos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // PESQUISAR POR NOME OU CÓDIGO
        private void PesquisarProdutos()
        {
            try
            {
                string pesquisa = txtPesquisa.Text.Trim();

                if (string.IsNullOrWhiteSpace(pesquisa))
                {
                    MessageBox.Show(
                        "Digite um nome ou código para pesquisar.");
                    return;
                }

                ProdutoDAO dao = new ProdutoDAO();

                var produtos = dao.Listar()
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.Nome) &&
                         p.Nome.IndexOf(
                             pesquisa,
                             StringComparison.OrdinalIgnoreCase) >= 0)
                        ||
                        (!string.IsNullOrEmpty(p.Codigo) &&
                         p.Codigo.IndexOf(
                             pesquisa,
                             StringComparison.OrdinalIgnoreCase) >= 0))
                    .ToList();

                dgvProdutos.DataSource = null;
                dgvProdutos.DataSource = produtos;

                dgvProdutos.ClearSelection();
                dgvProdutos.CurrentCell = null;
                idProdutoSelecionado = 0;

                if (produtos.Count == 0)
                {
                    MessageBox.Show(
                        "Nenhum produto foi encontrado.",
                        "Pesquisa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao pesquisar produtos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CADASTRAR PRODUTO
        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNome.Text) ||
                cmbCategoria.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPrecoVenda.Text) ||
                string.IsNullOrWhiteSpace(txtPrecoCusto.Text))
            {
                MessageBox.Show(
                    "Preencha todos os campos obrigatórios.");
                return;
            }

            if (!decimal.TryParse(txtPrecoVenda.Text, out decimal precoVenda) ||
                !decimal.TryParse(txtPrecoCusto.Text, out decimal precoCusto))
            {
                MessageBox.Show(
                    "Informe valores válidos para os preços.");
                return;
            }

            if (precoVenda < 0 || precoCusto < 0)
            {
                MessageBox.Show("Os preços não podem ser negativos.");
                return;
            }

            try
            {
                Produto produto = new Produto
                {
                    Codigo = txtCodigo.Text.Trim(),
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim(),
                    IdCategoria = Convert.ToInt32(
                        cmbCategoria.SelectedValue),
                    PrecoVenda = precoVenda,
                    PrecoCusto = precoCusto,
                    Status = cmbStatus.Text
                };

                ProdutoDAO dao = new ProdutoDAO();

                if (dao.Cadastrar(produto))
                {
                    MessageBox.Show(
                        "Produto cadastrado com sucesso!");
                    CarregarProdutos();
                    LimparCampos();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao cadastrar produto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // EDITAR PRODUTO
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idProdutoSelecionado == 0)
            {
                MessageBox.Show(
                    "Selecione um produto na tabela.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNome.Text) ||
                cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show(
                    "Preencha os campos obrigatórios.");
                return;
            }

            if (!decimal.TryParse(txtPrecoVenda.Text, out decimal precoVenda) ||
                !decimal.TryParse(txtPrecoCusto.Text, out decimal precoCusto))
            {
                MessageBox.Show(
                    "Informe valores válidos para os preços.");
                return;
            }

            if (precoVenda < 0 || precoCusto < 0)
            {
                MessageBox.Show(
                    "Os preços não podem ser negativos.");
                return;
            }

            try
            {
                Produto produto = new Produto
                {
                    IdProduto = idProdutoSelecionado,
                    Codigo = txtCodigo.Text.Trim(),
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim(),
                    IdCategoria = Convert.ToInt32(
                        cmbCategoria.SelectedValue),
                    PrecoVenda = precoVenda,
                    PrecoCusto = precoCusto,
                    Status = cmbStatus.Text
                };

                ProdutoDAO dao = new ProdutoDAO();

                if (dao.Atualizar(produto))
                {
                    MessageBox.Show(
                        "Produto atualizado com sucesso!");
                    CarregarProdutos();
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show(
                        "Nenhum produto foi atualizado.");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao editar produto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // EXCLUIR PRODUTO
        private void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (idProdutoSelecionado == 0)
            {
                MessageBox.Show(
                    "Selecione um produto na tabela.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este produto?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    ProdutoDAO dao = new ProdutoDAO();

                    if (dao.Excluir(idProdutoSelecionado))
                    {
                        MessageBox.Show(
                            "Produto excluído com sucesso!");
                        CarregarProdutos();
                        LimparCampos();
                    }
                }
                catch (Exception erro)
                {
                    MessageBox.Show(
                        erro.Message,
                        "Erro ao excluir produto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // SELECIONAR PRODUTO
        private void DgvProdutos_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow == null ||
                dgvProdutos.CurrentRow.IsNewRow)
                return;

            DataGridViewRow linha = dgvProdutos.CurrentRow;

            if (!dgvProdutos.Columns.Contains("IdProduto") ||
                linha.Cells["IdProduto"].Value == null)
                return;

            idProdutoSelecionado = Convert.ToInt32(
                linha.Cells["IdProduto"].Value);

            txtCodigo.Text =
                linha.Cells["Codigo"].Value?.ToString() ?? "";
            txtNome.Text =
                linha.Cells["Nome"].Value?.ToString() ?? "";
            txtDescricao.Text =
                linha.Cells["Descricao"].Value?.ToString() ?? "";
            txtPrecoVenda.Text =
                linha.Cells["PrecoVenda"].Value?.ToString() ?? "";
            txtPrecoCusto.Text =
                linha.Cells["PrecoCusto"].Value?.ToString() ?? "";
            cmbStatus.Text =
                linha.Cells["Status"].Value?.ToString() ?? "Ativo";

            cmbCategoria.SelectedValue =
                linha.Cells["IdCategoria"].Value;
        }

        // LIMPAR CAMPOS
        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            txtPrecoVenda.Clear();
            txtPrecoCusto.Clear();

            cmbCategoria.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;

            idProdutoSelecionado = 0;

            dgvProdutos.ClearSelection();
            dgvProdutos.CurrentCell = null;
        }
    }
}
