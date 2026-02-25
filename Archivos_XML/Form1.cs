using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Archivos_XML
{
    public partial class Form1 : Form
    {
        // Le pondremos "Registro" para que las etiquetas XML tengan ese nombre.
        DataTable tablaDatos = new DataTable("Registro");
        string rutaArchivoActual = ""; // Variable para almacenar la ruta del archivo XML abierto o creado
        public Form1()
        {
            InitializeComponent();
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
           
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos XML (*.xml)|*.xml|Todos los archivos (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = openFileDialog.FileName;

                try
                {
                    // SOLUCIÓN: Usamos un DataSet temporal porque este SÍ puede adivinar 
                    // la estructura (esquema) del XML automáticamente.
                    DataSet ds = new DataSet();
                    ds.ReadXml(rutaArchivoActual);

                    // Verificamos si el DataSet logró leer al menos una tabla del archivo
                    if (ds.Tables.Count > 0)
                    {
                        // Reemplazamos nuestra tabla en memoria con la que leyó el DataSet
                        tablaDatos = ds.Tables[0];

                        // Por seguridad, le volvemos a poner el nombre para cuando queramos guardar
                        tablaDatos.TableName = "Registro";

                        // Mostramos los datos en pantalla
                        dgvDatos.DataSource = tablaDatos;

                        // Bloquear todas las celdas cargadas (como ya lo teníamos)
                        foreach (DataGridViewRow fila in dgvDatos.Rows)
                        {
                            foreach (DataGridViewCell celda in fila.Cells)
                            {
                                celda.ReadOnly = true;
                            }
                        }
                    }
                    else
                    {
                        // Si el archivo XML estaba completamente en blanco o mal formado
                        MessageBox.Show("El archivo XML está vacío o no tiene formato de tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo XML:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
            saveFileDialog.Title = "Crear nuevo archivo XML";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Guardamos la ruta del nuevo archivo
                rutaArchivoActual = saveFileDialog.FileName;

                // Limpiamos la tabla en pantalla
                tablaDatos.Clear();
                tablaDatos.Columns.Clear();

                // Creamos unas columnas por defecto
                tablaDatos.Columns.Add("Columna1");
                //tama;ano del largo de la columna del dise;o del DataGridView.
                



                // 3. Guardamos la estructura vacía en el archivo XML físico
                tablaDatos.WriteXml(rutaArchivoActual);

                // Refrescamos el DataGridView
                dgvDatos.DataSource = null;
                dgvDatos.DataSource = tablaDatos;

                MessageBox.Show("Archivo XML nuevo creado. Ya puedes empezar a agregar datos en la tabla.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            // Verifica que haya una fila seleccionada y que no sea la fila vacía de nuevo ingreso
            if (dgvDatos.CurrentCell != null && !dgvDatos.Rows[dgvDatos.CurrentRow.Index].IsNewRow)
            {
                dgvDatos.Rows.RemoveAt(dgvDatos.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila válida para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void dgvDatos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Al momento de que el usuario termina de escribir, bloqueamos esa celda específica
            dgvDatos.Rows[e.RowIndex].Cells[e.ColumnIndex].ReadOnly = true;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentCell != null && !dgvDatos.Rows[dgvDatos.CurrentRow.Index].IsNewRow)
            {
                dgvDatos.CurrentCell.ReadOnly = false;
                dgvDatos.BeginEdit(true);
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila válida para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardarArchivo_Click(object sender, EventArgs e)
        {
            // 1. Aseguramos que cualquier edición en la celda se confirme
            dgvDatos.EndEdit();
            tablaDatos.AcceptChanges();

            // 2. Verificamos si realmente hay un archivo abierto
            if (string.IsNullOrEmpty(rutaArchivoActual))
            {
                MessageBox.Show("No hay ningún archivo abierto para guardar. Primero abre un archivo XML.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // Salimos del método para no causar un error
            }

            try
            {
                // 4. SOBRESCRIBIMOS EL XML: En una sola línea volcamos toda la tabla al archivo
                tablaDatos.WriteXml(rutaArchivoActual);

                MessageBox.Show("Los cambios se han guardado en el archivo XML original.",
                                "Guardado Exitoso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar guardar el archivo:\n\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnElimicarArchivo_Click(object sender, EventArgs e)
        {
            // 1. Verificamos si realmente hay un archivo abierto en este momento
            if (string.IsNullOrEmpty(rutaArchivoActual))
            {
                MessageBox.Show("No hay ningún archivo abierto para eliminar.",
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // Salimos para evitar errores
            }

            // 2. Pedimos confirmación al usuario (¡Por seguridad!)
            DialogResult confirmacion = MessageBox.Show($"¿Estás seguro de que deseas eliminar permanentemente el archivo:\n{rutaArchivoActual}?",
                                                        "Confirmar Eliminación",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning);

            // 3. Si el usuario hace clic en "Sí"
            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    // 4. Eliminamos el archivo físico del disco duro
                    File.Delete(rutaArchivoActual);

                    // 5. Limpiamos la memoria y la pantalla para que quede en blanco
                    rutaArchivoActual = "";       // Olvidamos la ruta
                    tablaDatos.Clear();           // Borramos los datos de memoria
                    tablaDatos.Columns.Clear();   // Borramos las columnas
                    dgvDatos.DataSource = null;   // Desvinculamos la tabla para que se vea vacía

                    MessageBox.Show("El archivo ha sido eliminado correctamente de tu computadora.",
                                    "Archivo Eliminado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // Si el archivo está abierto en otro programa y Windows no deja borrarlo
                    MessageBox.Show("Error al intentar eliminar el archivo:\n\n" + ex.Message,
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }
    }
}
  
