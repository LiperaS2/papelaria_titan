
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmCompras : Form
    {
        private ComboBox cmbFornecedor;
        private ComboBox cmbProduto;
        private NumericUpDown numQuantidade;
        private TextBox txtPreco;
        private DataGridView dgvItens;
        private Label lblTotal;
        private Button btnAdicionar;
        private Button btnRemover;
        private Button btnFinalizar;
        private Button btnAtualizar;

        private readonly List<ItemPedidoCompra> itens =
            new List<ItemPedidoCompra>();

        private readonly Dictionary<int, string> nomesProdutos =
            new Dictionary<int, string>();

        public FrmCompras()
        {
            InitializeComponent();
            CarregarFornecedores();
            CarregarProdutos();
            AtualizarTabela();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Compras";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Label titulo = new Label
            {
                Text = "REGISTRAR COMPRA",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 45, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblFornecedor = new Label
            {
                Text = "Fornecedor:",
                Location = new Point(30, 85),
                AutoSize = true
            };

            cmbFornecedor = new ComboBox
            {
                Location = new Point(30, 112),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblProduto = new Label
            {
                Text = "Produto:",
                Location = new Point(330, 85),
                AutoSize = true
            };

            cmbProduto = new ComboBox
            {
                Location = new Point(330, 112),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblQuantidade = new Label
            {
                Text = "Quantidade:",
                Location = new Point(600, 85),
                AutoSize = true
            };

            numQuantidade = new NumericUpDown
            {
                Location = new Point(600, 112),
                Width = 100,
                Minimum = 1,
                Maximum = 100000,
                Value = 1
            };

            Label lblPreco = new Label
            {
                Text = "Preço unitário:",
                Location = new Point(720, 85),
                AutoSize = true
            };

            txtPreco = new TextBox
            {
                Location = new Point(720, 112),
                Width = 150,
                ReadOnly = true
            };

            cmbProduto.SelectedIndexChanged += (s, e) =>
            {
                if (cmbProduto.SelectedItem is Produto produto)
                    txtPreco.Text = produto.PrecoCusto.ToString("C2");
                else
                    txtPreco.Clear();
            };

            btnAdicionar = new Button
            {
                Text = "Adicionar produto",
                Location = new Point(30, 160),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdicionar.Click += BtnAdicionar_Click;

            btnRemover = new Button
            {
                Text = "Remover item",
                Location = new Point(200, 160),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(220, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRemover.Click += BtnRemover_Click;

            dgvItens = new DataGridView
            {
                Location = new Point(30, 220),
                Size = new Size(840, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };

            lblTotal = new Label
            {
                Text = "Total: R$ 0,00",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 45, 80),
                Location = new Point(650, 520),
                AutoSize = true
            };

            btnFinalizar = new Button
            {
                Text = "Finalizar compra",
                Location = new Point(690, 565),
                Size = new Size(180, 42),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnFinalizar.Click += BtnFinalizar_Click;

            btnAtualizar = new Button
            {
                Text = "Atualizar dados",
                Location = new Point(30, 565),
                Size = new Size(150, 42),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAtualizar.Click += (s, e) =>
            {
                CarregarFornecedores();
                CarregarProdutos();
            };

            this.Controls.AddRange(new Control[]
            {
                titulo,
                lblFornecedor, cmbFornecedor,
                lblProduto, cmbProduto,
                lblQuantidade, numQuantidade,
                lblPreco, txtPreco,
                btnAdicionar, btnRemover,
                dgvItens, lblTotal,
                btnFinalizar, btnAtualizar
            });
        }

        private void CarregarFornecedores()
        {
            try
            {
                cmbFornecedor.DataSource = new FornecedorDAO().Listar();
                cmbFornecedor.DisplayMember = "Nome";
                cmbFornecedor.ValueMember = "IdFornecedor";
                cmbFornecedor.SelectedIndex = -1;
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao carregar fornecedores");
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                cmbProduto.DataSource = new ProdutoDAO().ListarAtivos();
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "IdProduto";
                cmbProduto.SelectedIndex = -1;
                txtPreco.Clear();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Erro ao carregar produtos");
            }
        }

        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            if (!(cmbProduto.SelectedItem is Produto produto))
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            ItemPedidoCompra existente = itens.FirstOrDefault(
                x => x.IdProduto == produto.IdProduto);

            if (existente != null)
            {
                existente.Quantidade += Convert.ToInt32(numQuantidade.Value);
            }
            else
            {
                itens.Add(new ItemPedidoCompra
                {
                    IdProduto = produto.IdProduto,
                    Quantidade = Convert.ToInt32(numQuantidade.Value),
                    PrecoUnitario = produto.PrecoCusto
                });
            }

            AtualizarTabela();
        }

        private void AtualizarTabela()
        {
            var dados = itens.Select(item => new
            {
                Produto = nomesProdutos.ContainsKey(item.IdProduto)
                    ? nomesProdutos[item.IdProduto]
                    : ObterNomeProduto(item.IdProduto),
                item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                Subtotal = item.Quantidade * item.PrecoUnitario
            }).ToList();

            dgvItens.DataSource = null;
            dgvItens.DataSource = dados;

            if (dgvItens.Columns["PrecoUnitario"] != null)
                dgvItens.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";

            if (dgvItens.Columns["Subtotal"] != null)
                dgvItens.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            decimal total = itens.Sum(
                x => x.Quantidade * x.PrecoUnitario);

            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private string ObterNomeProduto(int idProduto)
        {
            Produto produto = (cmbProduto.DataSource as List<Produto>)?
                .FirstOrDefault(x => x.IdProduto == idProduto);

            return produto?.Nome ?? "Produto " + idProduto;
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (dgvItens.CurrentRow == null ||
                dgvItens.CurrentRow.Index >= itens.Count)
            {
                MessageBox.Show("Selecione um item para remover.");
                return;
            }

            itens.RemoveAt(dgvItens.CurrentRow.Index);
            AtualizarTabela();
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (cmbFornecedor.SelectedItem == null)
            {
                MessageBox.Show("Selecione um fornecedor.");
                return;
            }

            if (itens.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto.");
                return;
            }

            decimal total = itens.Sum(
                x => x.Quantidade * x.PrecoUnitario);

            PedidoCompra pedido = new PedidoCompra
            {
                IdFornecedor = Convert.ToInt32(cmbFornecedor.SelectedValue),
                IdUsuario = 1,
                DataPedido = DateTime.Now,
                ValorTotal = total,
                Status = "Recebido"
            };

            try
            {
                bool sucesso = new PedidoCompraDAO().Registrar(pedido, itens);

                if (sucesso)
                {
                    MessageBox.Show(
                        "Compra registrada com sucesso!\nEstoque atualizado.",
                        "Papelaria Titan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    itens.Clear();
                    AtualizarTabela();
                    cmbFornecedor.SelectedIndex = -1;
                    cmbProduto.SelectedIndex = -1;
                    numQuantidade.Value = 1;
                    txtPreco.Clear();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao finalizar compra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
