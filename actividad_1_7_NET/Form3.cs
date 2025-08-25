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
    public partial class Form3: Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public void cargarDatos()
        {
            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                dgvProductos.DataSource = db.Productos.ToList();
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.cargarDatos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                // Crear nuevo producto
                Productos nuevoProducto = new Productos
                {
                    Nombre = txtNombre.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text),
                    Talla = txtTalla.Text
                };

                // Agregar a la base de datos
                db.Productos.Add(nuevoProducto);
                db.SaveChanges();

                // Actualizar el DataGridView
                cargarDatos();

                // Limpiar campos
                txtNombre.Clear();
                txtPrecio.Clear();
                txtStock.Clear();
                txtTalla.Clear();

                MessageBox.Show("Producto agregado correctamente.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int idBuscado;
            if (int.TryParse(txtNombre.Text, out idBuscado))
            {
                using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
                {
                    var producto = db.Productos.Find(idBuscado);
                    if (producto != null)
                    {
                        txtNombre.Text = producto.Nombre;
                        txtPrecio.Text = producto.Precio.ToString();
                        txtStock.Text = producto.Stock.ToString();
                        txtTalla.Text = producto.Talla;
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Ingrese un ID válido.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int idModificar;
            if (int.TryParse(txtNombre.Text, out idModificar))
            {
                using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
                {
                    var producto = db.Productos.Find(idModificar);
                    if (producto != null)
                    {
                        producto.Nombre = txtNombre.Text;
                        producto.Precio = decimal.Parse(txtPrecio.Text);
                        producto.Stock = int.Parse(txtStock.Text);
                        producto.Talla = txtTalla.Text;

                        db.SaveChanges();
                        cargarDatos();
                        MessageBox.Show("Producto modificado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Ingrese un ID válido.");
            }
        }
    }

    
}
