using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividad_1_7_NET
{
    public partial class Form4: Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            string inputNombre = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el nombre del producto:", "Agregar Producto");
            string inputCantidad = Microsoft.VisualBasic.Interaction.InputBox("Ingrese la cantidad:", "Agregar Producto");

            if (string.IsNullOrWhiteSpace(inputNombre) || !int.TryParse(inputCantidad, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Datos inválidos.");
                return;
            }

            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                var producto = db.Productos.FirstOrDefault(p => p.Nombre == inputNombre);

                if (producto != null)
                {
                    decimal subtotal = producto.Precio * cantidad;
                    dgvCarrito.Rows.Add(producto.IdProducto, producto.Nombre, producto.Precio, cantidad, subtotal);
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.");
                }
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.CurrentRow != null)
            {
                dgvCarrito.Rows.Remove(dgvCarrito.CurrentRow);
            }
            else
            {
                MessageBox.Show("Seleccione una fila para quitar.");
            }
        }

        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null || dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente y agregue al menos un producto.");
                return;
            }

            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                int idCliente = (int)cmbClientes.SelectedValue;

                Ventas nuevaVenta = new Ventas
                {
                    IdCliente = idCliente,
                    FechaVenta = DateTime.Now
                };

                db.Ventas.Add(nuevaVenta);
                db.SaveChanges(); // Guarda para obtener el ID de la venta

                foreach (DataGridViewRow row in dgvCarrito.Rows)
                {
                    DetalleVentas detalle = new DetalleVentas
                    {
                        IdVenta = nuevaVenta.IdVenta,
                        IdProducto = Convert.ToInt32(row.Cells["IdProducto"].Value),
                        Precio = Convert.ToDecimal(row.Cells["Precio"].Value),
                        Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                    };

                    db.DetalleVentas.Add(detalle);
                }

                db.SaveChanges();
                MessageBox.Show("Venta guardada exitosamente.");
                dgvCarrito.Rows.Clear();
            }
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCarrito.Columns.Add("IdProducto", "ID");
            dgvCarrito.Columns.Add("Nombre", "Nombre");
            dgvCarrito.Columns.Add("Precio", "Precio");
            dgvCarrito.Columns.Add("Cantidad", "Cantidad");
            dgvCarrito.Columns.Add("Subtotal", "Subtotal");

            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                cmbClientes.DataSource = db.Clientes.ToList();
                cmbClientes.DisplayMember = "Nombre";
                cmbClientes.ValueMember = "IdCliente";
            }
        }
    }
}
