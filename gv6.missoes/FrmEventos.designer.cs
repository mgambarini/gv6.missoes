
namespace EventoApp
{
    partial class FrmEventos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCodEve;
        private System.Windows.Forms.TextBox txtTipEve;
        private System.Windows.Forms.TextBox txtNomEve;
        private System.Windows.Forms.DateTimePicker dtpDatEve;
        private System.Windows.Forms.ComboBox cboFlgAtv;
        private System.Windows.Forms.Button btnAjuda;
        private System.Windows.Forms.Button btnPrimeiro;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnProximo;
        private System.Windows.Forms.Button btnUltimo;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Label lblCodEve;
        private System.Windows.Forms.Label lblTipEve;
        private System.Windows.Forms.Label lblNomEve;
        private System.Windows.Forms.Label lblDatEve;
        private System.Windows.Forms.Label lblFlgAtv;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCodEve = new System.Windows.Forms.TextBox();
            this.txtTipEve = new System.Windows.Forms.TextBox();
            this.txtNomEve = new System.Windows.Forms.TextBox();
            this.dtpDatEve = new System.Windows.Forms.DateTimePicker();
            this.cboFlgAtv = new System.Windows.Forms.ComboBox();
            this.btnAjuda = new System.Windows.Forms.Button();
            this.btnPrimeiro = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnProximo = new System.Windows.Forms.Button();
            this.btnUltimo = new System.Windows.Forms.Button();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.lblCodEve = new System.Windows.Forms.Label();
            this.lblTipEve = new System.Windows.Forms.Label();
            this.lblNomEve = new System.Windows.Forms.Label();
            this.lblDatEve = new System.Windows.Forms.Label();
            this.lblFlgAtv = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCodEve
            // 
            this.txtCodEve.Location = new System.Drawing.Point(70, 18);
            this.txtCodEve.Name = "txtCodEve";
            this.txtCodEve.Size = new System.Drawing.Size(80, 22);
            this.txtCodEve.TabIndex = 1;
            // 
            // txtTipEve
            // 
            this.txtTipEve.Location = new System.Drawing.Point(100, 22);
            this.txtTipEve.Name = "txtTipEve";
            this.txtTipEve.Size = new System.Drawing.Size(150, 22);
            this.txtTipEve.TabIndex = 1;
            // 
            // txtNomEve
            // 
            this.txtNomEve.Location = new System.Drawing.Point(100, 52);
            this.txtNomEve.Name = "txtNomEve";
            this.txtNomEve.Size = new System.Drawing.Size(400, 22);
            this.txtNomEve.TabIndex = 3;
            // 
            // dtpDatEve
            // 
            this.dtpDatEve.Location = new System.Drawing.Point(100, 82);
            this.dtpDatEve.Name = "dtpDatEve";
            this.dtpDatEve.Size = new System.Drawing.Size(150, 22);
            this.dtpDatEve.TabIndex = 5;
            // 
            // cboFlgAtv
            // 
            this.cboFlgAtv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFlgAtv.Items.AddRange(new object[] {
            "Sim",
            "Não"});
            this.cboFlgAtv.Location = new System.Drawing.Point(100, 112);
            this.cboFlgAtv.Name = "cboFlgAtv";
            this.cboFlgAtv.Size = new System.Drawing.Size(80, 24);
            this.cboFlgAtv.TabIndex = 7;
            // 
            // btnAjuda
            // 
            this.btnAjuda.Location = new System.Drawing.Point(160, 16);
            this.btnAjuda.Name = "btnAjuda";
            this.btnAjuda.Size = new System.Drawing.Size(30, 23);
            this.btnAjuda.TabIndex = 2;
            this.btnAjuda.Text = "?";
            // 
            // btnPrimeiro
            // 
            this.btnPrimeiro.Location = new System.Drawing.Point(662, 39);
            this.btnPrimeiro.Name = "btnPrimeiro";
            this.btnPrimeiro.Size = new System.Drawing.Size(35, 23);
            this.btnPrimeiro.TabIndex = 2;
            this.btnPrimeiro.Text = "|<";
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(692, 39);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(25, 23);
            this.btnAnterior.TabIndex = 3;
            this.btnAnterior.Text = "<";
            // 
            // btnProximo
            // 
            this.btnProximo.Location = new System.Drawing.Point(715, 39);
            this.btnProximo.Name = "btnProximo";
            this.btnProximo.Size = new System.Drawing.Size(25, 23);
            this.btnProximo.TabIndex = 4;
            this.btnProximo.Text = ">";
            // 
            // btnUltimo
            // 
            this.btnUltimo.Location = new System.Drawing.Point(735, 39);
            this.btnUltimo.Name = "btnUltimo";
            this.btnUltimo.Size = new System.Drawing.Size(35, 23);
            this.btnUltimo.TabIndex = 5;
            this.btnUltimo.Text = ">|";
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Location = new System.Drawing.Point(662, 70);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(108, 23);
            this.btnAdicionar.TabIndex = 6;
            this.btnAdicionar.Text = "Adicionar";
            // 
            // btnExcluir
            // 
            this.btnExcluir.Location = new System.Drawing.Point(662, 110);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(108, 23);
            this.btnExcluir.TabIndex = 7;
            this.btnExcluir.Text = "Excluir";
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(662, 155);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(108, 23);
            this.btnSair.TabIndex = 8;
            this.btnSair.Text = "Sair";
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // lblCodEve
            // 
            this.lblCodEve.Location = new System.Drawing.Point(10, 20);
            this.lblCodEve.Name = "lblCodEve";
            this.lblCodEve.Size = new System.Drawing.Size(100, 23);
            this.lblCodEve.TabIndex = 0;
            this.lblCodEve.Text = "Código";
            // 
            // lblTipEve
            // 
            this.lblTipEve.Location = new System.Drawing.Point(10, 25);
            this.lblTipEve.Name = "lblTipEve";
            this.lblTipEve.Size = new System.Drawing.Size(100, 23);
            this.lblTipEve.TabIndex = 0;
            this.lblTipEve.Text = "Tipo Evento";
            // 
            // lblNomEve
            // 
            this.lblNomEve.Location = new System.Drawing.Point(10, 55);
            this.lblNomEve.Name = "lblNomEve";
            this.lblNomEve.Size = new System.Drawing.Size(100, 23);
            this.lblNomEve.TabIndex = 2;
            this.lblNomEve.Text = "Nome Evento";
            // 
            // lblDatEve
            // 
            this.lblDatEve.Location = new System.Drawing.Point(10, 85);
            this.lblDatEve.Name = "lblDatEve";
            this.lblDatEve.Size = new System.Drawing.Size(100, 23);
            this.lblDatEve.TabIndex = 4;
            this.lblDatEve.Text = "Data Evento";
            // 
            // lblFlgAtv
            // 
            this.lblFlgAtv.Location = new System.Drawing.Point(10, 115);
            this.lblFlgAtv.Name = "lblFlgAtv";
            this.lblFlgAtv.Size = new System.Drawing.Size(100, 23);
            this.lblFlgAtv.TabIndex = 6;
            this.lblFlgAtv.Text = "Ativo ?";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox1.Controls.Add(this.lblCodEve);
            this.groupBox1.Controls.Add(this.txtCodEve);
            this.groupBox1.Controls.Add(this.btnAjuda);
            this.groupBox1.Location = new System.Drawing.Point(20, 15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(614, 50);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.groupBox2.Controls.Add(this.lblTipEve);
            this.groupBox2.Controls.Add(this.txtTipEve);
            this.groupBox2.Controls.Add(this.lblNomEve);
            this.groupBox2.Controls.Add(this.txtNomEve);
            this.groupBox2.Controls.Add(this.lblDatEve);
            this.groupBox2.Controls.Add(this.dtpDatEve);
            this.groupBox2.Controls.Add(this.lblFlgAtv);
            this.groupBox2.Controls.Add(this.cboFlgAtv);
            this.groupBox2.Location = new System.Drawing.Point(20, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(614, 150);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // FrmEventos
            // 
            this.ClientSize = new System.Drawing.Size(782, 341);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnPrimeiro);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.btnProximo);
            this.Controls.Add(this.btnUltimo);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnSair);
            this.Name = "FrmEventos";
            this.Text = "Cadastro de Eventos";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
