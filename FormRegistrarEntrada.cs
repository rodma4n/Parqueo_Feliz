using Oracle.ManagedDataAccess.Client;
using Parqueo_Feliz.Utilidades;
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
    public partial class FormRegistrarEntrada : Form
    {
        private string usuario;
        private string rol;

        public FormRegistrarEntrada(string usuario, string rol)
        {
            InitializeComponent();
            this.usuario = usuario;
            this.rol = rol;
        }
    
        public FormRegistrarEntrada()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblPlaca_Click(object sender, EventArgs e)
        {

        }

        private void txtPlaca_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTarifa_Click(object sender, EventArgs e)
        {

        }

        private void txtTarifa_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)


        {
            string placa = txtPlaca.Text.Trim();
            string idTarifaTexto = txtTarifa.Text.Trim();

            if (placa == "" || idTarifaTexto == "")
            {
                lblMensaje.Text = "⚠️ Ingrese placa y tarifa";
                return;
            }

            try
            {
                int idTarifa = Convert.ToInt32(idTarifaTexto);

                using (var conn = ConexionOracle.ObtenerConexion())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    using (var cmd = new OracleCommand("UMGPARQUEO.INSERTAR_PARQUEO", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("p_placa", OracleDbType.Varchar2).Value = placa;
                        cmd.Parameters.Add("p_id_tarifa", OracleDbType.Int32).Value = idTarifa;

                        cmd.ExecuteNonQuery();
                        lblMensaje.Text = "✅ Entrada registrada correctamente";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "❌ Error: " + ex.Message;
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)

        {
            MenuPrincipal menu = new MenuPrincipal(usuario, rol);
            menu.Show();
            this.Close(); // Cierra el formulario actual
        }
    }
}
