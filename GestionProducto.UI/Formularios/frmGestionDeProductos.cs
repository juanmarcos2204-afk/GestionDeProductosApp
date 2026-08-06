using GestionProductos.Servicio;
using GestionProductos.Servicio.DTOs.Productos;

namespace GestionProducto.UI
{
    public partial class frmGestionDeProductos : Form
    {
        private readonly ProductoServicio _productoServicio;
        public frmGestionDeProductos()
        {
            InitializeComponent();
            _productoServicio = new ProductoServicio();
        }

        private void frmGestionDeProductos_Load(object sender, EventArgs e)
        {
            txtId.ReadOnly = true;
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = _productoServicio.ObtenerTodos();

        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                ProductoDTO dto = new ProductoDTO()
                {
                    Nombre = txtNombre.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text),
                };
    
                _productoServicio.RegistrarProducto(dto);

                MessageBox.Show("¡Producto registrado con éxito!");

                LimpiarCampos();
                ActualizarGrilla();

            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos para el Precio y el Stock."
                    , "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

                txtId.Text = fila.Cells["Id"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                txtPrecio.Text = fila.Cells["Precio"].Value?.ToString()?? "";
                txtStock.Text = fila.Cells["Stock"].Value?.ToString() ?? "";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);

                ProductoDTO dto = new ProductoDTO
                {
                    Nombre = txtNombre.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text),
                };

                _productoServicio.ModificarProducto(id, dto);

            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos para el Precio y el Stock."
                    , "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LimpiarCampos();
            ActualizarGrilla();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text) || !int.TryParse(txtId.Text, out int id))
                {
                    MessageBox.Show("Por favor, seleccione un producto de la lista", "Atención",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro que desea eliminar el producto selecionado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    _productoServicio.EliminarProducto(id);

                    MessageBox.Show("Producto eliminado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarCampos();
                    ActualizarGrilla();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
