using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parqueo_Feliz
{
    public partial class FormReportesDiarios : Form
    {
        private string usuario;
        private string rol;
        public FormReportesDiarios()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            new MenuPrincipal(usuario, rol).Show();
            this.Close();

        }

        private void FormReportesDiarios_Load(object sender, EventArgs e)
        {

        }
    }
}
