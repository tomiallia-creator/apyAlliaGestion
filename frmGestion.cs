using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace apyAlliaGestion
{
    public partial class frmGestion : Form
    {
        public frmGestion()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellido.Text == "" || txtTelefono.Text == "" || txtCorreo.Text == "" || cmbCategoria.Text == "")
            {
                MessageBox.Show("Debe completar todos los campos", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvContactos.Rows.Add(txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text, cmbCategoria.Text);

            MessageBox.Show("Contacto agregado correctamente", "Agregar", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtNombre.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvContactos.CurrentRow == null || dgvContactos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Debe seleccionar un contacto para eliminar", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvContactos.Rows.Remove(dgvContactos.CurrentRow);

            MessageBox.Show("Contacto eliminado correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
             if (dgvContactos.CurrentRow == null)
             {
                MessageBox.Show("Seleccione un contacto para editar");
                return;
             }

                dgvContactos.CurrentRow.Cells[0].Value = txtNombre.Text;
                dgvContactos.CurrentRow.Cells[1].Value = txtApellido.Text;
                dgvContactos.CurrentRow.Cells[2].Value = txtTelefono.Text;
                dgvContactos.CurrentRow.Cells[3].Value = txtCorreo.Text;
                dgvContactos.CurrentRow.Cells[4].Value = cmbCategoria.Text;

                MessageBox.Show("Contacto editado correctamente");

                txtNombre.Clear();
                txtApellido.Clear();
                txtTelefono.Clear();
                txtCorreo.Clear();
                cmbCategoria.SelectedIndex = -1;
        }

        private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvContactos.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtApellido.Text = dgvContactos.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtTelefono.Text = dgvContactos.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtCorreo.Text = dgvContactos.Rows[e.RowIndex].Cells[3].Value.ToString();
                cmbCategoria.Text = dgvContactos.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.ToLower();

            foreach (DataGridViewRow fila in dgvContactos.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }

                string nombre = fila.Cells[0].Value.ToString().ToLower();
                string telefono = fila.Cells[2].Value.ToString().ToLower();
                string correo = fila.Cells[3].Value.ToString().ToLower();

                if (nombre.Contains(buscar) || telefono.Contains(buscar) || correo.Contains(buscar))
                {
                    fila.Visible = true;
                }
                else
                {
                    fila.Visible = false;
                }

                //me ayude con claude profe pq no me acuerdo todo pq lo estoy terminando mientras estoy de vacaciones :( para que vea lo responsable que soy jajaja
                // de todas formas le pregunto a la IA para que sirve cada termino asi lo voy aprendiendo y recordando... abrazo!
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            //aca agregue un btn en vez d un label asi queda mas encuadrado todo se veia choto con el label le puse 
            // enabled false y listo por eso capaz se ve de distinto color
        }
    }
}
