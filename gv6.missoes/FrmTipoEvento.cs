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
    public partial class FrmTipoEvento : Form
    {
        int indiceAtual = 0;

        public FrmTipoEvento()
        {
             InitializeComponent();        
           
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnanterior_Click(object sender, EventArgs e)
        {
            if (indiceAtual > 0)
            {
                indiceAtual--;
           //     labelRegistro.Text = registros[indiceAtual];
            }
        }

        private void btnproximo_Click(object sender, EventArgs e)
        {
            //if (indiceAtual < registros.Count - 1)
            //{
            //    indiceAtual++;
            //    labelRegistro.Text = registros[indiceAtual];
            //}
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FrmTipoEvento_Load(object sender, EventArgs e)
        {

        }
    }
}
