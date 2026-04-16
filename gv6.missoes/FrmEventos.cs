
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EventoApp
{
    public partial class FrmEventos : Form
    {
        private readonly List<Evento> eventos = new List<Evento>();
        private int indiceAtual = 0;

        public FrmEventos()
        {
            InitializeComponent();
            btnPrimeiro.Click += btnPrimeiro_Click;
            btnAnterior.Click += btnAnterior_Click;
            btnProximo.Click += btnProximo_Click;
            btnUltimo.Click += btnUltimo_Click;
            btnAdicionar.Click += btnAdicionar_Click;
            btnExcluir.Click += btnExcluir_Click;
            InicializarDados();
            ExibirEvento();
        }

        private void InicializarDados()
        {
            eventos.Add(new Evento(1, 101, "Evento de Tecnologia", new DateTime(2025, 5, 1), "Sim"));
            eventos.Add(new Evento(2, 102, "Feira de Ciências", new DateTime(2025, 6, 15), "Não"));
            eventos.Add(new Evento(3, 103, "Workshop de C#", new DateTime(2025, 7, 20), "Sim"));
        }

        private void ExibirEvento()
        {
            if (eventos.Count == 0) return;
            var evt = eventos[indiceAtual];
            txtCodEve.Text = evt.CodEve.ToString();
            txtTipEve.Text = evt.TipEve.ToString();
            txtNomEve.Text = evt.NomEve;
            dtpDatEve.Value = evt.DatEve;
            cboFlgAtv.SelectedItem = evt.FlgAtv;
        }

        private void btnPrimeiro_Click(object sender, EventArgs e)
        {
            if (eventos.Count == 0) return;
            indiceAtual = 0;
            ExibirEvento();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (indiceAtual > 0)
            {
                indiceAtual--;
                ExibirEvento();
            }
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            if (indiceAtual < eventos.Count - 1)
            {
                indiceAtual++;
                ExibirEvento();
            }
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            if (eventos.Count == 0) return;
            indiceAtual = eventos.Count - 1;
            ExibirEvento();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTipEve.Text, out var tipoEvento))
            {
                MessageBox.Show("Informe um tipo de evento numérico.");
                txtTipEve.Focus();
                return;
            }

            var ativo = cboFlgAtv.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(ativo))
            {
                ativo = "Sim";
            }

            var novo = new Evento(
                eventos.Count + 1,
                tipoEvento,
                txtNomEve.Text,
                dtpDatEve.Value,
                ativo
            );

            eventos.Add(novo);
            indiceAtual = eventos.Count - 1;
            MessageBox.Show("Evento adicionado com sucesso!");
            ExibirEvento();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (eventos.Count == 0) return;
            eventos.RemoveAt(indiceAtual);
            indiceAtual = Math.Max(0, indiceAtual - 1);
            MessageBox.Show("Evento excluído!");
            ExibirEvento();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }

    public class Evento
    {
        public int CodEve { get; set; }
        public int TipEve { get; set; }
        public string NomEve { get; set; }
        public DateTime DatEve { get; set; }
        public string FlgAtv { get; set; }

        public Evento(int cod, int tip, string nome, DateTime data, string ativo)
        {
            CodEve = cod;
            TipEve = tip;
            NomEve = nome;
            DatEve = data;
            FlgAtv = ativo;
        }
    }
}
