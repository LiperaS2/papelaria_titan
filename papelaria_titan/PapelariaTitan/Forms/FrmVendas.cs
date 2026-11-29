
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using papelaria_titan.DAO;
using papelaria_titan.Models;

namespace papelaria_titan.Forms
{
    public class FrmVendas : Form
    {
        private ComboBox cmbCliente;
        private ComboBox cmbProduto;
        private NumericUpDown numQuantidade;
        private DataGridView dgvItens;
        private Label lblTotal;
        private Button btnAdicionar;
        private Button btnFinalizar;
        private Button btnRemover;

        private List<ItemVenda> itens = new List<ItemVenda>();

        public FrmVendas()
        {
            InitializeComponent();
            CarregarClientes();
            CarregarProdutos();
            AtualizarTabela();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Vendas";
            this.Size = new Size(1050, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label titulo = new Label();
            titulo.Text = "REGISTRAR VENDA";
            titulo.Font = new Font("Arial", 20, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(25, 55, 100);
            titulo.Location = new Point(30, 20);
            titulo.AutoSize = true;
            this.Controls.Add(titulo);

            CriarLabel("Cliente:", 40, 90);

            cmbCliente = new ComboBox();
            cmbCliente.Location = new Point(160, 85);
            cmbCliente.Size = new Size(350, 30);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "IdCliente";
            this.Controls.Add(cmbCliente);

            CriarLabel("Produto:", 40, 140);

            cmbProduto = new ComboBox();
            cmbProduto.Location = new Point(160, 135);
            cmbProduto.Size = new Size(350, 30);
            cmbProduto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "IdProduto";
            this.Controls.Add(cmbProduto);

            CriarLabel("Quantidade:", 40, 190);

            numQuantidade = new NumericUpDown();
            numQuantidade.Location = new Point(160, 185);
            numQuantidade.Size = new Size(150, 30);
            numQuantidade.Minimum = 1;
            numQuantidade.Maximum = 100000;
            numQuantidade.Value = 1;
            this.Controls.Add(numQuantidade);

            btnAdicionar = CriarBotao(
                "Adicionar Produto", 350, 183, 180, 38);

            btnAdicionar.Click += BtnAdicionar_Click;

            dgvItens = new DataGridView();
            dgvItens.Location = new Point(40, 250);
            dgvItens.Size = new Size(940, 280);
            dgvItens.ReadOnly = true;
            dgvItens.AllowUserToAddRows = false;
            dgvItens.AllowUserToDeleteRows = false;
            dgvItens.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvItens.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvItens.MultiSelect = false;
            dgvItens.RowHeadersVisible = false;
            dgvItens.BackgroundColor = Color.White;
            this.Controls.Add(dgvItens);

            btnRemover = CriarBotao(
                "Remover Item", 40, 550, 150, 40);

            btnRemover.Click += BtnRemover_Click;

            lblTotal = new Label();
            lblTotal.Text = "Total: R$ 0,00";
            lblTotal.Font = new Font(
                "Arial", 18, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(25, 55, 100);
            lblTotal.Location = new Point(650, 550);
            lblTotal.AutoSize = true;
            this.Controls.Add(lblTotal);

            btnFinalizar = CriarBotao(
                "FINALIZAR VENDA", 650, 610, 250, 50);

            btnFinalizar.Click += BtnFinalizar_Click;
        }

        private void CriarLabel(string texto, int x, int y)
        {
            Label label = new Label();
            label.Text = texto;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(label);
        }

        private Button CriarBotao(
            string texto, int x, int y, int largura, int altura)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Location = new Point(x, y);
            botao.Size = new Size(largura, altura);
            botao.BackColor = Color.FromArgb(25, 55, 100);
            botao.ForeColor = Color.White;
            botao.Font = new Font("Arial", 10, FontStyle.Bold);
            botao.FlatStyle = FlatStyle.Flat;
            botao.Cursor = Cursors.Hand;
            this.Controls.Add(botao);
            return botao;
        }

        private void CarregarClientes()
        {
            try
            {
                ClienteDAO dao = new ClienteDAO();

                cmbCliente.DataSource = dao.Listar();
                cmbCliente.DisplayMember = "Nome";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.SelectedIndex = -1;
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao carregar clientes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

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

        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedValue == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            try
            {
                int idProduto =
                    Convert.ToInt32(cmbProduto.SelectedValue);

                Produto produtoSelecionado =
                    (Produto)cmbProduto.SelectedItem;

                int quantidade = (int)numQuantidade.Value;

                ItemVenda existente =
                    itens.Find(i => i.IdProduto == idProduto);

                if (existente != null)
                {
                    existente.Quantidade += quantidade;
                    existente.Subtotal =
                        existente.Quantidade * existente.PrecoUnitario;
                }
                else
                {
                    ItemVenda item = new ItemVenda();

                    item.IdProduto = idProduto;
                    item.NomeProduto = produtoSelecionado.Nome;
                    item.Quantidade = quantidade;
                    item.PrecoUnitario = produtoSelecionado.PrecoVenda;
                    item.Subtotal =
                        item.Quantidade * item.PrecoUnitario;

                    itens.Add(item);
                }

                AtualizarTabela();

                cmbProduto.SelectedIndex = -1;
                numQuantidade.Value = 1;
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao adicionar produto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AtualizarTabela()
        {
            dgvItens.DataSource = null;

            dgvItens.DataSource = itens.ConvertAll(item => new
            {
                Produto = item.NomeProduto,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                Subtotal = item.Subtotal
            });

            if (dgvItens.Columns.Count > 0)
            {
                dgvItens.Columns["PrecoUnitario"]
                    .DefaultCellStyle.Format = "C2";

                dgvItens.Columns["Subtotal"]
                    .DefaultCellStyle.Format = "C2";
            }

            decimal total = 0;

            foreach (ItemVenda item in itens)
            {
                total += item.Subtotal;
            }

            lblTotal.Text = "Total: " +
                total.ToString("C2");
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (dgvItens.CurrentRow == null ||
                dgvItens.CurrentRow.Index >= itens.Count)
            {
                MessageBox.Show("Selecione um item para remover.");
                return;
            }

            int indice = dgvItens.CurrentRow.Index;

            itens.RemoveAt(indice);

            AtualizarTabela();
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Selecione um cliente.");
                return;
            }

            if (itens.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto.");
                return;
            }

            try
            {
                Venda venda = new Venda();

                venda.IdCliente =
                    Convert.ToInt32(cmbCliente.SelectedValue);

                // Utiliza o usuário administrador cadastrado.
                // O próximo ajuste será usar o usuário da sessão.
                venda.IdUsuario = 1;

                decimal total = 0;

                foreach (ItemVenda item in itens)
                {
                    total += item.Subtotal;
                }

                venda.ValorTotal = total;
                venda.Status = "Concluida";

                VendaDAO dao = new VendaDAO();

                int idVenda = dao.Registrar(venda, itens);

                MessageBox.Show(
                    "Venda registrada com sucesso!\nCódigo: " + idVenda,
                    "Papelaria Titan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                itens.Clear();
                AtualizarTabela();

                cmbCliente.SelectedIndex = -1;
                cmbProduto.SelectedIndex = -1;

                CarregarProdutos();
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao finalizar venda",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
