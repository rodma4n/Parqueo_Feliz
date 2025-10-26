using Oracle.ManagedDataAccess.Client;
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
    public partial class FormRegistrarSalida : Form
    {
        private string usuario;
        private string rol;

        public FormRegistrarSalida()
        {
            InitializeComponent();
            

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            MenuPrincipal menu = new MenuPrincipal(usuario, rol);
            menu.Show();
            this.Close();

        }

        private void FormRegistrarSalida_Load(object sender, EventArgs e)
        {

        }

        private void lblPlacaSalida_Click(object sender, EventArgs e)
        {

        }

        private void txtPlacaSalida_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblHoraDeEntrada_Click(object sender, EventArgs e)
        {

        }

        private void lblHoraSalida_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirmarSalida_Click(object sender, EventArgs e)
        {
            string placa = txtPlacaSalida.Text.Trim();

            if (string.IsNullOrWhiteSpace(placa))
            {
                MessageBox.Show("Ingrese la placa del vehículo.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Buscar registro activo
            using (OracleConnection conn = new OracleConnection("tu_conexion"))
            {
                conn.Open();
                string query = "SELECT hora_entrada FROM registros WHERE placa = :placa AND estado = 'Activo'";
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":placa", OracleDbType.Varchar2).Value = placa;
                    var reader = cmd.ExecuteReader();

                    if (!reader.Read())
                    {
                        MessageBox.Show("Este vehículo no está registrado como activo.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DateTime horaEntrada = reader.GetDateTime(0);
                    DateTime horaSalida = DateTime.Now;
                    TimeSpan tiempo = horaSalida - horaEntrada;
                    double horas = Math.Ceiling(tiempo.TotalHours);
                    double tarifa = ObtenerTarifaActual(); // Método que consulta la tarifa
                    double monto = horas * tarifa;

                    // 2. Mostrar en labels
                    lblHoraDeEntrada.Text = horaEntrada.ToString("HH:mm:ss");
                    lblHoraSalida.Text = horaSalida.ToString("HH:mm:ss");

                    // 3. Actualizar registro
                    string update = "UPDATE registros SET hora_salida = :salida, monto = :monto, estado = 'Finalizado' WHERE placa = :placa AND estado = 'Activo'";
                    using (OracleCommand updateCmd = new OracleCommand(update, conn))
                    {
                        updateCmd.Parameters.Add(":salida", OracleDbType.Date).Value = horaSalida;
                        updateCmd.Parameters.Add(":monto", OracleDbType.Double).Value = monto;
                        updateCmd.Parameters.Add(":placa", OracleDbType.Varchar2).Value = placa;
                        updateCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Salida registrada. Monto a pagar: Q{monto:F2}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }
    }
}
