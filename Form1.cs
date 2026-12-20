using System;
using System.Windows.Forms;

namespace NominaQuincenal
{
    public partial class Form1 : Form
    {
        // Constantes de la nómina
        const int HORAS_REGULARES = 88;
        const decimal FACTOR_EXTRA = 1.35m;
        const decimal TRANSPORTE = 1500m;
        const decimal AFP = 0.0287m;
        const decimal SFS = 0.0304m;

        // Acumuladores
        int cantidadEmpleados = 0;
        decimal totalBruto = 0;
        decimal totalDeducciones = 0;
        decimal totalNeto = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del empleado.");
                return;
            }

            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Seleccione el tipo de contrato.");
                return;
            }

            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo.");
                return;
            }

            int horas;

            if (!int.TryParse(txtHoras.Text, out horas)
                || horas < 1 || horas > 120)
            {
                MessageBox.Show("Ingrese horas válidas entre 1 y 120.");
                return;
            }

            decimal tarifa = 0;

            switch (cmbCargo.Text)
            {
                case "Auxiliar":
                    tarifa = 180m;
                    break;

                case "Técnico":
                    tarifa = 250m;
                    break;

                case "Supervisor":
                    tarifa = 350m;
                    break;

                case "Gerente":
                    tarifa = 500m;
                    break;
            }

            int horasRegulares = horas;
            int horasExtras = 0;

            if (horas > HORAS_REGULARES)
            {
                horasRegulares = HORAS_REGULARES;
                horasExtras = horas - HORAS_REGULARES;
            }

            decimal salarioRegular = horasRegulares * tarifa;

            decimal salarioExtra = horasExtras * tarifa * FACTOR_EXTRA;

            decimal incentivo = 0;

            if (chkTransporte.Checked)
            {
                incentivo = TRANSPORTE;
            }

            decimal bruto = salarioRegular + salarioExtra + incentivo;

            decimal deducciones = 0;

            if (rdbFijo.Checked)
            {
                decimal baseDeducciones = salarioRegular + salarioExtra;

                deducciones = baseDeducciones * (AFP + SFS);
            }

            decimal neto = bruto - deducciones;

            // Obtener los datos del empleado
            string nombre = txtNombre.Text;
            string cargo = cmbCargo.Text;

            // Agregar empleado al ListBox
            lstNomina.Items.Add(nombre + " | " + cargo +
                " | Neto: RD$ " + neto.ToString("N2"));

            // Actualizar acumuladores
            cantidadEmpleados++;
            totalBruto += bruto;
            totalDeducciones += deducciones;
            totalNeto += neto;

            // Limpiar campos para registrar otro empleado
            txtNombre.Clear();
            txtHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            chkTransporte.Checked = false;

            txtNombre.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            lblTotalEmpleados.Text = cantidadEmpleados.ToString();

            lblTotalBruto.Text = "RD$ " + totalBruto.ToString("N2");

            lblTotalDeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");

            lblTotalNeto.Text = "RD$ " + totalNeto.ToString("N2");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            chkTransporte.Checked = false;

            lstNomina.Items.Clear();

            cantidadEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            lblTotalEmpleados.Text = "0";
            lblTotalBruto.Text = "RD$ 0.00";
            lblTotalDeducciones.Text = "RD$ 0.00";
            lblTotalNeto.Text = "RD$ 0.00";

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
    "¿Está seguro de que desea salir?",
    "Confirmar salida",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}