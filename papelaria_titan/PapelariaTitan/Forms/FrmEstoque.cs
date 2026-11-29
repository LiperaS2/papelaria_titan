
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using papelaria_titan.DAO;

namespace papelaria_titan.Forms
{
    public class FrmEstoque : Form
    {
        private DataGridView dgvEstoque;
        private Button btnAtualizar;
        private Button btnEstoqueBaixo;
        private Button btnTodos;

        private Label lblTitulo;
        private Label lblSituacao;

        private EstoqueDAO estoqueDAO = new EstoqueDAO();

        private bool mostrarSomenteBaixo = false;

        public FrmEstoque()
        {
            InitializeComponent();
            CarregarEstoque();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Controle de Estoque";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitulo = new Label
            {
                Text = "CONTROLE DE ESTOQUE",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 100),
                Location = new Point(30, 25),
                AutoSize = true
            };

            btnAtualizar = new Button
            {
                Text = "Atualizar Estoque",
                Location = new Point(30, 85),
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(25, 55, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnAtualizar.Click += (sender, e) => CarregarEstoque();

            btnEstoqueBaixo = new Button
            {
                Text = "Mostrar Estoque Baixo",
                Location = new Point(210, 85),
                Size = new Size(190, 40),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnEstoqueBaixo.Click += (sender, e) =>
            {
                mostrarSomenteBaixo = true;
                CarregarEstoque();
            };

            btnTodos = new Button
            {
                Text = "Mostrar Todos",
                Location = new Point(420, 85),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnTodos.Click += (sender, e) =>
            {
                mostrarSomenteBaixo = false;
                CarregarEstoque();
            };

            lblSituacao = new Label
            {
                Text = "",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(30, 145),
                AutoSize = true
            };

            dgvEstoque = new DataGridView
            {
                Location = new Point(30, 185),
                Size = new Size(920, 390),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            this.Controls.Add(lblTitulo);
            this.Controls.Add(btnAtualizar);
            this.Controls.Add(btnEstoqueBaixo);
            this.Controls.Add(btnTodos);
            this.Controls.Add(lblSituacao);
            this.Controls.Add(dgvEstoque);
        }

        private void CarregarEstoque()
        {
            try
            {
                var todosProdutos = estoqueDAO.Listar();

                var produtos = mostrarSomenteBaixo
                    ? todosProdutos.Where(p =>
                        p.QuantidadeAtual <= p.QuantidadeMinima).ToList()
                    : todosProdutos;

                dgvEstoque.DataSource = null;
                dgvEstoque.DataSource = produtos;

                if (dgvEstoque.Columns.Count > 0)
                {
                    dgvEstoque.Columns["IdEstoque"].HeaderText = "Código";
                    dgvEstoque.Columns["IdProduto"].Visible = false;
                    dgvEstoque.Columns["NomeProduto"].HeaderText = "Produto";
                    dgvEstoque.Columns["QuantidadeAtual"].HeaderText = "Quantidade atual";
                    dgvEstoque.Columns["QuantidadeMinima"].HeaderText = "Quantidade mínima";
                    dgvEstoque.Columns["Situacao"].HeaderText = "Situação";
                }

                foreach (DataGridViewRow linha in dgvEstoque.Rows)
                {
                    if (linha.Cells["Situacao"].Value != null &&
                        linha.Cells["Situacao"].Value.ToString() == "Estoque Baixo")
                    {
                        linha.DefaultCellStyle.BackColor =
                            Color.FromArgb(255, 220, 220);

                        linha.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                }

                int quantidadeBaixa = todosProdutos.Count(p =>
                    p.QuantidadeAtual <= p.QuantidadeMinima);

                if (mostrarSomenteBaixo)
                {
                    lblSituacao.Text =
                        "Produtos com estoque baixo: " + produtos.Count;

                    if (produtos.Count == 0)
                    {
                        MessageBox.Show(
                            "Nenhum produto está com estoque baixo.",
                            "Controle de Estoque",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else
                {
                    lblSituacao.Text =
                        "Total de produtos: " + todosProdutos.Count +
                        " | Produtos com estoque baixo: " + quantidadeBaixa;
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar estoque",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
