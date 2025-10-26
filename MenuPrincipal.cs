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
    public partial class MenuPrincipal : Form
    {
        private string usuario;
        private string rol;

        public MenuPrincipal(string usuario, string rol)
        {
            InitializeComponent();
            this.Load += new EventHandler(MenuPrincipal_Load);
            this.BackgroundImage = Properties.Resources.Fondo;
            this.BackgroundImageLayout = ImageLayout.Zoom; // O Zoom, Center, según prefieras
            this.usuario = usuario;
            this.rol = rol;

        }
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenido.Text = $"Bienvenido {usuario} - Rol: {rol}";

            // Opcional: ocultar botones si no es administrador
            if (rol != "Administrador")
            {
                btnGestionDeTarifas.Visible = false;
                btnGestionDeUsuarios.Visible = false;
                btnVerBitacora.Visible = false;
            }
        }


        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            new FormRegistrarSalida().Show();
            this.Hide();

        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            new FormRegistrarEntrada().Show();
            this.Hide();

        }

        private void btnVerReportesDiarios_Click(object sender, EventArgs e)
        {
                new FormReportesDiarios().Show();
                this.Hide();

        }

        private void btnGestionDeTarifas_Click(object sender, EventArgs e)
        {
            new FormGestionDeTarifas().Show();
            this.Hide();

        }

        private void btnGestionDeUsuarios_Click(object sender, EventArgs e)
        {
            new FormGestionarUsuarios().Show();
            this.Hide();

        }

        private void btnVerBitacora_Click(object sender, EventArgs e)
        {
            new FormBitacora().Show();
            this.Hide();

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void lblBienvenido_Click(object sender, EventArgs e)
        {


        }
    }
}
