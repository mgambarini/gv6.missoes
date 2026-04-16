using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gv6.missoes
{
    public partial class FrmMenuprincipal : Form
    {
        public FrmMenuprincipal()
        {
            InitializeComponent();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTipoProd TpProd = new FrmTipoProd();
            TpProd.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tipoEventoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTipoEvento Tpevento = new FrmTipoEvento();
            Tpevento.Show();
        }
    }
}
