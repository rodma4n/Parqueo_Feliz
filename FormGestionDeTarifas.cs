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
    public partial class FormGestionDeTarifas : Form
    {
        private string usuario;
        private string rol;

        public FormGestionDeTarifas()
        {
            InitializeComponent();
        }
             private void FormGestionDeTarifas_Load(object sender, EventArgs e)
             {
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.SelectedIndex = 0;
            CargarTarifas();
             }
        

        private void CargarTarifas()
        {
            using (var conn = ConexionOracle.ObtenerConexion())
            {
                string query = "SELECT id_tarifa, monto, estado FROM tarifas ORDER BY id_tarifa";
                var adapter = new OracleDataAdapter(query, conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvTarifas.DataSource = dt;
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            new MenuPrincipal(usuario, rol).Show();
            this.Close();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblIngresarNuevoMonto_Click(object sender, EventArgs e)
        {

        }

        private void txtIngresarMonto_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtIngresarMonto.Text, out double monto))
            {
                MessageBox.Show("Monto inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string estado = cmbEstado.SelectedItem.ToString();

            using (var conn = ConexionOracle.ObtenerConexion())
            {
                string insert = "INSERT INTO tarifas (monto, estado) VALUES (:monto, :estado)";
                using (var cmd = new OracleCommand(insert, conn))
                {
                    cmd.Parameters.Add(":monto", OracleDbType.Double).Value = monto;
                    cmd.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                    cmd.ExecuteNonQuery();
                }
            }

            CargarTarifas();
            MessageBox.Show("✅ Tarifa agregada correctamente.");
            txtIngresarMonto.Clear();

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvTarifas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una tarifa para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtIngresarMonto.Text, out double nuevoMonto))
            {
                MessageBox.Show("Monto inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idTarifa = Convert.ToInt32(dgvTarifas.SelectedRows[0].Cells["id_tarifa"].Value);

            using (var conn = ConexionOracle.ObtenerConexion())
            {
                string update = "UPDATE tarifas SET monto = :monto WHERE id_tarifa = :id";
                using (var cmd = new OracleCommand(update, conn))
                {
                    cmd.Parameters.Add(":monto", OracleDbType.Double).Value = nuevoMonto;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = idTarifa;
                    cmd.ExecuteNonQuery();
                }
            }

            CargarTarifas();
            MessageBox.Show("✅ Tarifa modificada correctamente.");
            txtIngresarMonto.Clear();

        }
    }
}
