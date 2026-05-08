using GestionEstudiantes.Models;
using GestionEstudiantes.Services;

namespace GestionEstudiantes
{
    public partial class Form1 : Form
    {
        private int idSeleccionado = 0;
        private EstudianteService service = new EstudianteService();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgvEstudiantes.DataSource = service.ObtenerOrdenados();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtCarrera.Clear();
            txtPromedio.Clear();
            idSeleccionado = 0;
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
         string.IsNullOrWhiteSpace(txtCarrera.Text) ||
         string.IsNullOrWhiteSpace(txtPromedio.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return;
            }

            if (!decimal.TryParse(txtPromedio.Text, out decimal promedio))
            {
                MessageBox.Show("Ingrese un promedio válido");
                return;
            }

            if (promedio < 0 || promedio > 10)
            {
                MessageBox.Show("El promedio debe estar entre 0 y 10");
                return;
            }

            // CREAR OBJETO
            Estudiante est = new Estudiante
            {
                Nombre = txtNombre.Text,
                Carrera = txtCarrera.Text,
                Promedio = promedio
            };

            service.Registrar(est);

            MessageBox.Show("Estudiante registrado correctamente");

            CargarDatos();
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvEstudiantes.DataSource = service.BuscarPorCarrera(txtBuscarCarrera.Text);
            txtBuscarCarrera.Clear();
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dgvEstudiantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idSeleccionado = Convert.ToInt32(dgvEstudiantes.Rows[e.RowIndex].Cells["Id"].Value);

                txtNombre.Text = dgvEstudiantes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtCarrera.Text = dgvEstudiantes.Rows[e.RowIndex].Cells["Carrera"].Value.ToString();
                txtPromedio.Text = dgvEstudiantes.Rows[e.RowIndex].Cells["Promedio"].Value.ToString();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un estudiante");
                return;
            }

            if (!decimal.TryParse(txtPromedio.Text, out decimal promedio))
            {
                MessageBox.Show("Promedio inválido");
                return;
            }

            Estudiante est = new Estudiante
            {
                Id = idSeleccionado,
                Nombre = txtNombre.Text,
                Carrera = txtCarrera.Text,
                Promedio = promedio
            };

            service.Actualizar(est);

            MessageBox.Show("Estudiante actualizado");

            CargarDatos();
            Limpiar();
            idSeleccionado = 0;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un estudiante");
                return;
            }

            var confirm = MessageBox.Show("¿Seguro que deseas eliminar?", "Confirmar", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                service.Eliminar(idSeleccionado);

                MessageBox.Show("Estudiante eliminado");

                CargarDatos();
                Limpiar();
                idSeleccionado = 0;
            }
        }
    }
}
