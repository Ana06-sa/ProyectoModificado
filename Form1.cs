using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoModificado
{
    public partial class Gestor : Form
    {
        private Repositorio<Estudiante> _repositorio = new Repositorio<Estudiante>();
        public Gestor()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            double promedio = CalcularPromedioRecursivo(0, 0);
            MessageBox.Show("Promedio general: " + promedio.ToString("0.00"));
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEdad.Text, out int edad) ||
               !double.TryParse(txtCalificacion.Text, out double calificacion) ||
               string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Complete todos los campos con datos válidos.");
                return;
            }

            Estudiante nuevo = new Estudiante
            {
                Id = _repositorio.Contar() + 1,
                Nombre = txtNombre.Text,
                Edad = edad,
                Calificacion = calificacion
            };

            string mensaje = _repositorio.Agregar(nuevo);
            MessageBox.Show(mensaje);
            LimpiarCampos();

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtEstudiantes.Clear();
            foreach (var est in _repositorio.Listar())
            {
                txtEstudiantes.AppendText(est.ToString() + Environment.NewLine);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int idBuscado))
            {
                MessageBox.Show("Ingrese un ID válido.");
                return;
            }

            var encontrado = BuscarRecursivo(idBuscado, 0);

            if (encontrado != null)
                MessageBox.Show("Encontrado: " + encontrado.ToString());
            else
                MessageBox.Show("Estudiante no encontrado");
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtCalificacion.Clear();
        }
        private double CalcularPromedioRecursivo(int index, double suma)
        {
            if (index == _repositorio.Contar())
                return _repositorio.Contar() == 0 ? 0 : suma / _repositorio.Contar();

            Estudiante est = _repositorio.Obtener(index);
            return CalcularPromedioRecursivo(index + 1, suma + est.Calificacion);
        }
        private Estudiante BuscarRecursivo(int id, int index)
        {
            if (index >= _repositorio.Contar()) return null;

            Estudiante actual = _repositorio.Obtener(index);
            if (actual != null && actual.Id == id) return actual;

            return BuscarRecursivo(id, index + 1);
        }

    }
}
