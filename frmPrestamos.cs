namespace PrestamosBiblioteca
{
    public partial class frmPrestamos : Form
    {
        bool prestamoActivo = false;
        DateTime fechaLimite;
        decimal moraAcumulada = 0;
        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void txtEstudiante_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                txtEstudiante.Text.Trim(), @"^[\p{L} ]+$"))
            {
                errorProvider1.SetError(txtEstudiante,
                    "Ingrese un nombre válido");
                valido = false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                txtCodigo.Text, @"^[0-9]{4}$"))
            {
                errorProvider1.SetError(txtCodigo,
                    "Debe contener 4 dígitos");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo,
                    "Ingrese el título");
                valido = false;
            }

            if (!int.TryParse(txtDias.Text, out int dias)
                || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias,
                    "Ingrese entre 1 y 15 días");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos",
                    "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);

            lblFechaLimite.Text = "Fecha límite: " +
                fechaLimite.ToString("dd/MM/yyyy");

            prestamoActivo = true;

            txtEstudiante.Enabled = false;
            txtCodigo.Enabled = false;
            txtTitulo.Enabled = false;
            txtDias.Enabled = false;
            dtpPrestamo.Enabled = false;
            btnPrestar.Enabled = false;
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un préstamo registrado",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion,
                    "La fecha de devolución no puede ser anterior al préstamo");

                MessageBox.Show("Fecha inválida",
                    "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("¿Desea confirmar la devolución?",
                "Confirmación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int retraso = Math.Max(0,
                (dtpDevolucion.Value.Date - fechaLimite).Days);

            decimal mora = retraso * 25;
            moraAcumulada += mora;

            if (retraso > 0)
            {
                MessageBox.Show("El libro fue entregado con retraso",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            lblResultado.Text = $"Retraso: {retraso} días - Mora: RD${mora:F2}";

            lblTotalMora.Text = $"Mora acumulada: RD${moraAcumulada:F2}";

            MessageBox.Show(
                $"Días de retraso: {retraso}\nMora a pagar: RD${mora:F2}",
                "Información", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            prestamoActivo = false;

            txtEstudiante.Enabled = true;
            txtCodigo.Enabled = true;
            txtTitulo.Enabled = true;
            txtDias.Enabled = true;
            dtpPrestamo.Enabled = true;
            btnPrestar.Enabled = true;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del programa?",
    "Confirmar salida",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
