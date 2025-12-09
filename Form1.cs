using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace DiccionarioAppGUI
{
    public partial class Form1 : Form
    {
        // DICCIONARIO para almacenar las notas de los alumnos
        private Dictionary<string, double> notasAlumnos = new Dictionary<string, double>();

        public Form1()
        {
            InitializeComponent();
            
            // Agregar algunos datos de ejemplo al iniciar
            // Iniciar con la lista vacía
            // notasAlumnos.Add("Juan Pérez", 8.5);
            // notasAlumnos.Add("Ana Lopez", 9.0);
            // notasAlumnos.Add("Carlos Ruiz", 7.5);
            
            // Mostrar los datos iniciales
            ActualizarTabla();
            ActualizarContador();
        }

        // MÉTODO 1: AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreAgregar.Text.Trim();
            string notaTexto = txtNotaAgregar.Text.Trim();

            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que el alumno no exista ya (ContainsKey)
            if (notasAlumnos.ContainsKey(nombre))
            {
                MessageBox.Show($"El alumno '{nombre}' ya existe en el sistema.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la nota sea un número válido
            if (!double.TryParse(notaTexto, out double nota))
            {
                MessageBox.Show("Por favor, ingrese una nota válida.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la nota esté entre 0 y 10
            if (nota < 0 || nota > 10)
            {
                MessageBox.Show("La nota debe estar entre 0 y 10.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // AGREGAR al diccionario usando Add()
            notasAlumnos.Add(nombre, nota);

            MessageBox.Show($"✓ Alumno '{nombre}' agregado con nota {nota}", "Éxito", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar campos
            txtNombreAgregar.Clear();
            txtNotaAgregar.Clear();

            // Actualizar la tabla y contador
            ActualizarTabla();
            ActualizarContador();
        }

        // MÉTODO 2: MODIFICAR
        private void btnModificar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreModificar.Text.Trim();
            string notaTexto = txtNotaModificar.Text.Trim();

            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar que el alumno exista (ContainsKey)
            if (!notasAlumnos.ContainsKey(nombre))
            {
                MessageBox.Show($"El alumno '{nombre}' no existe en el sistema.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la nota sea un número válido
            if (!double.TryParse(notaTexto, out double nuevaNota))
            {
                MessageBox.Show("Por favor, ingrese una nota válida.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que la nota esté entre 0 y 10
            if (nuevaNota < 0 || nuevaNota > 10)
            {
                MessageBox.Show("La nota debe estar entre 0 y 10.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Guardar nota anterior para mostrar
            double notaAnterior = notasAlumnos[nombre];

            // MODIFICAR usando indexador [key] = value
            notasAlumnos[nombre] = nuevaNota;

            MessageBox.Show($"✓ Nota de '{nombre}' modificada:\n{notaAnterior} → {nuevaNota}", "Éxito", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar campos
            txtNombreModificar.Clear();
            txtNotaModificar.Clear();

            // Actualizar la tabla
            ActualizarTabla();
        }

        // MÉTODO 3: ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreEliminar.Text.Trim();

            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar que el alumno exista (ContainsKey)
            if (!notasAlumnos.ContainsKey(nombre))
            {
                MessageBox.Show($"El alumno '{nombre}' no existe en el sistema.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener la nota antes de eliminar
            double nota = notasAlumnos[nombre];

            // Confirmar eliminación
            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de eliminar a '{nombre}' (Nota: {nota})?", 
                "Confirmar eliminación", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                // ELIMINAR usando Remove()
                notasAlumnos.Remove(nombre);

                MessageBox.Show($"✓ Alumno '{nombre}' eliminado correctamente.", "Éxito", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar campo
                txtNombreEliminar.Clear();

                // Actualizar la tabla y contador
                ActualizarTabla();
                ActualizarContador();
            }
        }

        // MÉTODO 4: BUSCAR / RECUPERAR POR CLAVE
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreBuscar.Text.Trim();

            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingrese un nombre.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // BUSCAR usando TryGetValue (forma segura)
            if (notasAlumnos.TryGetValue(nombre, out double nota))
            {
                string estado = ObtenerEstado(nota);
                lblResultadoBusqueda.Text = $"✓ Encontrado:\nNota: {nota:F1}\nEstado: {estado}";
                lblResultadoBusqueda.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblResultadoBusqueda.Text = $"✗ Alumno '{nombre}'\nno encontrado";
                lblResultadoBusqueda.ForeColor = System.Drawing.Color.Red;
            }
        }

        // MÉTODO 5: CONTAR
        private void btnContar_Click(object sender, EventArgs e)
        {
            ActualizarContador();
            
            // Mostrar también aprobados y reprobados
            int aprobados = notasAlumnos.Values.Count(n => n >= 6.0);
            int reprobados = notasAlumnos.Count - aprobados;

            MessageBox.Show(
                $"📊 Total de alumnos: {notasAlumnos.Count}\n\n" +
                $"✓ Aprobados (≥6.0): {aprobados}\n" +
                $"✗ Reprobados (<6.0): {reprobados}", 
                "Contador de Alumnos", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
        }

        // MÉTODO 6: MOSTRAR TODOS
        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            ActualizarTabla();
            MessageBox.Show("Lista actualizada con todos los alumnos.", "Información", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // MÉTODO 7: ORDENAR (por nombre)
        private void btnOrdenarNombre_Click(object sender, EventArgs e)
        {
            if (notasAlumnos.Count == 0)
            {
                MessageBox.Show("No hay alumnos para ordenar.", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ORDENAR usando OrderBy (LINQ)
            var ordenado = notasAlumnos.OrderBy(x => x.Key);
            ActualizarTabla(ordenado);

            MessageBox.Show("Lista ordenada alfabéticamente por nombre.", "Información", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // MÉTODO 8: ORDENAR (por nota)
        private void btnOrdenarNota_Click(object sender, EventArgs e)
        {
            if (notasAlumnos.Count == 0)
            {
                MessageBox.Show("No hay alumnos para ordenar.", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ORDENAR usando OrderByDescending (LINQ) - de mayor a menor
            var ordenado = notasAlumnos.OrderByDescending(x => x.Value);
            ActualizarTabla(ordenado);

            MessageBox.Show("Lista ordenada por nota (mayor a menor).", "Información", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // MÉTODO EXTRA: ESTADÍSTICAS
        private void btnCalcularEstadisticas_Click(object sender, EventArgs e)
        {
            if (notasAlumnos.Count == 0)
            {
                MessageBox.Show("No hay alumnos registrados.", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Usar métodos de LINQ con Values
            double promedio = notasAlumnos.Values.Average();
            double notaMaxima = notasAlumnos.Values.Max();
            double notaMinima = notasAlumnos.Values.Min();
            var mejorAlumno = notasAlumnos.First(x => x.Value == notaMaxima);
            var peorAlumno = notasAlumnos.First(x => x.Value == notaMinima);

            int aprobados = notasAlumnos.Values.Count(n => n >= 6.0);
            double porcentaje = (aprobados * 100.0) / notasAlumnos.Count;

            lblEstadisticas.Text = 
                $"📈 Promedio: {promedio:F2}\n" +
                $"⭐ Mejor: {mejorAlumno.Key} ({notaMaxima:F1})\n" +
                $"⭐ Peor: {peorAlumno.Key} ({notaMinima:F1})\n" +
                $"✓ Aprobados: {porcentaje:F1}%";
        }

        // Método auxiliar para actualizar la tabla
        private void ActualizarTabla(IEnumerable<KeyValuePair<string, double>> datos = null)
        {
            // Si no se proporciona datos, usar el diccionario completo
            var datosAMostrar = datos ?? notasAlumnos;

            // Crear DataTable para el DataGridView
            DataTable dt = new DataTable();
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Nota", typeof(double));
            dt.Columns.Add("Estado", typeof(string));

            // Llenar el DataTable
            foreach (var alumno in datosAMostrar)
            {
                dt.Rows.Add(alumno.Key, alumno.Value, ObtenerEstado(alumno.Value));
            }


            // Asignar al DataGridView
            dataGridViewAlumnos.DataSource = dt;
        }

        // Método auxiliar para actualizar el contador
        private void ActualizarContador()
        {
            lblContador.Text = $"Total alumnos: {notasAlumnos.Count}";
        }

        // Método auxiliar para obtener el estado según la nota
        private string ObtenerEstado(double nota)
        {
            if (nota >= 9.0) return "⭐ Excelente";
            if (nota >= 8.0) return "✓ Muy Bien";
            if (nota >= 7.0) return "✓ Bien";
            if (nota >= 6.0) return "✓ Aprobado";
            return "✗ Reprobado";
        }
    }
}
