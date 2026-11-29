
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using papelaria_titan.DAO;

namespace papelaria_titan.Forms
{
    public class FrmHistoricoVendas : Form
    {
        private DataGridView dgvVendas;

        private Label lblTitulo;
        private Label lblTotalVendas;
        private Label lblFaturamento;
        private Label lblTicketMedio;

        private DateTimePicker dtpDataInicial;
        private DateTimePicker dtpDataFinal;

        private Button btnAtualizar;
        private Button btnLimpar;

        private VendaDAO vendaDAO = new VendaDAO();

        public FrmHistoricoVendas()
        {
            InitializeComponent();
            CarregarVendas();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Relatório de Vendas";
            this.Size = new Size(1150, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitulo = new Label
            {
                Text = "RELATÓRIO DE VENDAS",
                Font = new Font("Arial", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 100),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblInicial = new Label
            {
                Text = "Data inicial:",
                Location = new Point(35, 90),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            dtpDataInicial = new DateTimePicker
            {
                Location = new Point(35, 115),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-30)
            };

            Label lblFinal = new Label
            {
                Text = "Data final:",
                Location = new Point(210, 90),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            dtpDataFinal = new DateTimePicker
            {
                Location = new Point(210, 115),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            btnAtualizar = new Button
            {
                Text = "Gerar relatório",
                Location = new Point(390, 110),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(25, 55, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnAtualizar.Click += (s, e) => CarregarVendas();

            btnLimpar = new Button
            {
                Text = "Mostrar todas",
                Location = new Point(555, 110),
                Size = new Size(140, 35),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnLimpar.Click += (s, e) =>
            {
                dtpDataInicial.Value = DateTime.Today.AddYears(-10);
                dtpDataFinal.Value = DateTime.Today;
                CarregarVendas();
            };

            lblTotalVendas = new Label
            {
                Text = "Quantidade: 0",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(35, 175),
                AutoSize = true
            };

            lblFaturamento = new Label
            {
                Text = "Faturamento: R$ 0,00",
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 163, 74),
                Location = new Point(300, 175),
                AutoSize = true
            };

            lblTicketMedio = new Label
            {
                Text = "Ticket médio: R$ 0,00",
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 55, 100),
                Location = new Point(650, 175),
                AutoSize = true
            };

            dgvVendas = new DataGridView
            {
                Location = new Point(30, 225),
                Size = new Size(1070, 440),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblInicial);
            this.Controls.Add(dtpDataInicial);
            this.Controls.Add(lblFinal);
            this.Controls.Add(dtpDataFinal);
            this.Controls.Add(btnAtualizar);
            this.Controls.Add(btnLimpar);
            this.Controls.Add(lblTotalVendas);
            this.Controls.Add(lblFaturamento);
            this.Controls.Add(lblTicketMedio);
            this.Controls.Add(dgvVendas);
        }

        private void CarregarVendas()
        {
            try
            {
                if (dtpDataInicial.Value.Date > dtpDataFinal.Value.Date)
                {
                    MessageBox.Show(
                        "A data inicial não pode ser maior que a data final.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var todasVendas = vendaDAO.Listar();

                var vendas = todasVendas
                    .Where(v =>
                        v.DataVenda.Date >= dtpDataInicial.Value.Date &&
                        v.DataVenda.Date <= dtpDataFinal.Value.Date)
                    .ToList();

                dgvVendas.DataSource = null;
                dgvVendas.DataSource = vendas;

                if (dgvVendas.Columns.Count > 0)
                {
                    dgvVendas.Columns["IdVenda"].HeaderText = "Código";
                    dgvVendas.Columns["IdCliente"].Visible = false;
                    dgvVendas.Columns["IdUsuario"].Visible = false;

                    dgvVendas.Columns["NomeCliente"].HeaderText = "Cliente";
                    dgvVendas.Columns["NomeUsuario"].HeaderText = "Vendedor";
                    dgvVendas.Columns["DataVenda"].HeaderText = "Data da venda";
                    dgvVendas.Columns["ValorTotal"].HeaderText = "Valor total";
                    dgvVendas.Columns["Status"].HeaderText = "Status";

                    dgvVendas.Columns["DataVenda"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    dgvVendas.Columns["ValorTotal"]
                        .DefaultCellStyle.Format = "C2";
                }

                decimal faturamento = vendas.Sum(v => v.ValorTotal);

                decimal ticketMedio = vendas.Count > 0
                    ? faturamento / vendas.Count
                    : 0;

                lblTotalVendas.Text =
                    "Quantidade de vendas: " + vendas.Count;

                lblFaturamento.Text =
                    "Faturamento: " + faturamento.ToString("C2");

                lblTicketMedio.Text =
                    "Ticket médio: " + ticketMedio.ToString("C2");
            }
            catch (Exception erro)
            {
                MessageBox.Show(
                    erro.Message,
                    "Erro ao gerar relatório",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
