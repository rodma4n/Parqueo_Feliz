using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using Parqueo_Feliz.Utilidades;

namespace Parqueo_Feliz
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.BackgroundImage = Properties.Resources.FondoM;
            this.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (usuario == "" || clave == "")
            {
                lblError.Text = "⚠️ Ingrese usuario y contraseña";
                return;
            }

            try
            {
                using (var conn = ConexionOracle.ObtenerConexion())
                {
                    string sql = "SELECT ROL FROM USUARIO WHERE NOMBRE = :usuario AND CLAVE = :clave"; using (var cmd = new OracleCommand(sql, conn))
                    {
                        cmd.Parameters.Add(":usuario", OracleDbType.Varchar2).Value = usuario;
                        cmd.Parameters.Add(":clave", OracleDbType.Varchar2).Value = clave;
                        var rol = cmd.ExecuteScalar();

                        if (rol != null)
                        {
                            MessageBox.Show($"Bienvenido {usuario} - Rol: {rol}");
                            MenuPrincipal menu = new MenuPrincipal(usuario, rol.ToString());
                            menu.Show();
                            this.Hide();
                            // Abrir menú principal si lo deseas
                        }
                        else
                        {
                            lblError.Text = "❌ Usuario o contraseña incorrectos";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
