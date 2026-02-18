using System.Data;
using System.IO;

namespace archivosSecuenciales
{
    public partial class Form1 : Form
    {
        private DataTable filesTable;

        public Form1()
        {
            InitializeComponent();
            InitializeFilesTable();
        }

        private void InitializeFilesTable()
        {
            filesTable = new DataTable();
            filesTable.Columns.Add("Name", typeof(string));
            filesTable.Columns.Add("Description", typeof(string));
            filesTable.Columns.Add("FullPath", typeof(string));

            dgvFiles.DataSource = filesTable;

            dgvProperties.DataSource = new DataTable();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string desc = txtDescription.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ingrese un nombre de archivo.");
                return;
            }

            // Ask folder to create in
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                return;

            string folder = folderBrowserDialog1.SelectedPath;
            string path = Path.Combine(folder, name);

            try
            {
                // Create file and write description inside
                File.WriteAllText(path, desc);
                MessageBox.Show($"Archivo creado en: {path}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear archivo: " + ex.Message);
            }
        }

        private void btnAddToGrid_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string desc = txtDescription.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ingrese un nombre para agregar al grid.");
                return;
            }

            // Optionally ask for file path
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            string full = openFileDialog1.FileName;
            filesTable.Rows.Add(name, desc, full);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string path = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el archivo: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string path = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            try
            {
                File.Delete(path);
                filesTable.Rows.RemoveAt(dgvFiles.CurrentRow.Index);
                MessageBox.Show("Archivo eliminado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message);
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string source = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                return;

            string destFolder = folderBrowserDialog1.SelectedPath;
            string dest = Path.Combine(destFolder, Path.GetFileName(source));

            try
            {
                File.Move(source, dest);
                dgvFiles.CurrentRow.Cells[2].Value = dest;
                MessageBox.Show("Archivo movido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mover: " + ex.Message);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string source = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                return;

            string destFolder = folderBrowserDialog1.SelectedPath;
            string dest = Path.Combine(destFolder, Path.GetFileName(source));

            try
            {
                File.Copy(source, dest);
                MessageBox.Show("Archivo copiado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al copiar: " + ex.Message);
            }
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string source = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Nuevo nombre de archivo (sin ruta):", "Renombrar", Path.GetFileName(source));
            if (string.IsNullOrEmpty(newName))
                return;

            string dest = Path.Combine(Path.GetDirectoryName(source) ?? string.Empty, newName);
            try
            {
                File.Move(source, dest);
                dgvFiles.CurrentRow.Cells[0].Value = newName;
                dgvFiles.CurrentRow.Cells[2].Value = dest;
                MessageBox.Show("Archivo renombrado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al renombrar: " + ex.Message);
            }
        }

        private void btnShowProperties_Click(object sender, EventArgs e)
        {
            if (dgvFiles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return;
            }

            string path = dgvFiles.CurrentRow.Cells[2].Value as string;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return;
            }

            var fi = new FileInfo(path);
            var props = new DataTable();
            props.Columns.Add("Propiedad", typeof(string));
            props.Columns.Add("Valor", typeof(string));

            props.Rows.Add("Nombre", fi.Name);
            props.Rows.Add("Ruta", fi.FullName);
            props.Rows.Add("Tamaño (bytes)", fi.Length.ToString());
            props.Rows.Add("Creado", fi.CreationTime.ToString());
            props.Rows.Add("Última modificación", fi.LastWriteTime.ToString());

            dgvProperties.DataSource = props;
        }

        private void dgvFiles_SelectionChanged(object sender, EventArgs e)
        {
            // Optionally auto-show properties when selection changes
        }
    }
}
