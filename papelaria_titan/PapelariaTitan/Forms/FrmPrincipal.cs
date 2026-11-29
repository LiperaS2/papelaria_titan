
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace papelaria_titan.Forms
{
    public class FrmPrincipal : Form
    {
        private Label lblTitulo;
        private Label lblSubtitulo;

        private string nivelAcesso;

        public FrmPrincipal(string nivelAcesso)
        {
            this.nivelAcesso = nivelAcesso;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Papelaria Titan - Sistema Gerenciador";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 650);
            this.MinimumSize = new Size(850, 550);
            this.BackColor = Color.White;

            Panel painelTopo = new Panel();
            painelTopo.Dock = DockStyle.Top;
            painelTopo.Height = 100;
            painelTopo.BackColor = Color.FromArgb(25, 55, 100);

            lblTitulo = new Label();
            lblTitulo.Text = "PAPELARIA TITAN";
            lblTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(30, 20);

            lblSubtitulo = new Label();
            lblSubtitulo.Text = "Sistema de Gerenciamento - " + nivelAcesso;
            lblSubtitulo.Font = new Font("Arial", 11);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(35, 65);

            painelTopo.Controls.Add(lblTitulo);
            painelTopo.Controls.Add(lblSubtitulo);

            Panel painelMenu = new Panel();
            painelMenu.Dock = DockStyle.Left;
            painelMenu.Width = 220;
            painelMenu.BackColor = Color.FromArgb(235, 240, 248);
            painelMenu.AutoScroll = true;

            List<string> opcoes = new List<string>
            {
                "Produtos",
                "Categorias",
                "Clientes",
                "Fornecedores",
                "Estoque",
                "Movimentações",
                "Vendas",
                "Histórico de Vendas",
                "Compras"
            };

            // Apenas administradores podem gerenciar usuários.
            if (string.Equals(
                nivelAcesso?.Trim(),
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                opcoes.Add("Usuários");
            }

            int posicaoY = 20;

            foreach (string opcao in opcoes)
            {
                Button botao = new Button();

                botao.Text = opcao;
                botao.Size = new Size(190, 45);
                botao.Location = new Point(15, posicaoY);
                botao.Font = new Font("Arial", 10);
                botao.BackColor = Color.White;
                botao.ForeColor = Color.FromArgb(25, 55, 100);
                botao.FlatStyle = FlatStyle.Flat;
                botao.Cursor = Cursors.Hand;

                if (opcao == "Categorias")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmCategorias().ShowDialog();
                    };
                }
                else if (opcao == "Produtos")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmProdutos().ShowDialog();
                    };
                }
                else if (opcao == "Clientes")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmClientes().ShowDialog();
                    };
                }
                else if (opcao == "Fornecedores")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmFornecedores().ShowDialog();
                    };
                }
                else if (opcao == "Estoque")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmEstoque().ShowDialog();
                    };
                }
                else if (opcao == "Movimentações")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmMovimentacoesEstoque().ShowDialog();
                    };
                }
                else if (opcao == "Vendas")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmVendas().ShowDialog();
                    };
                }
                else if (opcao == "Histórico de Vendas")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmHistoricoVendas().ShowDialog();
                    };
                }
                else if (opcao == "Compras")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmCompras().ShowDialog();
                    };
                }
                else if (opcao == "Usuários")
                {
                    botao.Click += (sender, e) =>
                    {
                        new FrmUsuarios().ShowDialog();
                    };
                }

                painelMenu.Controls.Add(botao);
                posicaoY += 55;
            }

            Label lblBemVindo = new Label();
            lblBemVindo.Text = "Bem-vindo ao sistema!";
            lblBemVindo.Font = new Font("Arial", 22, FontStyle.Bold);
            lblBemVindo.ForeColor = Color.FromArgb(25, 55, 100);
            lblBemVindo.AutoSize = true;
            lblBemVindo.Location = new Point(300, 180);

            Label lblDescricao = new Label();
            lblDescricao.Text =
                "Selecione uma opção no menu lateral para começar.";
            lblDescricao.Font = new Font("Arial", 12);
            lblDescricao.AutoSize = true;
            lblDescricao.Location = new Point(300, 230);

            this.Controls.Add(lblDescricao);
            this.Controls.Add(lblBemVindo);
            this.Controls.Add(painelMenu);
            this.Controls.Add(painelTopo);
        }
    }
}
