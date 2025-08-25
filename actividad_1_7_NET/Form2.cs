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
    public partial class Form2: Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                // Crear nuevo producto
                Clientes nuevoCliente = new Clientes
                {
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text
                };

                // Agregar a la base de datos
                db.Clientes.Add(nuevoCliente);
                db.SaveChanges();

                // Actualizar el DataGridView
                cargarDatos();

                // Limpiar campos
                txtNombre.Clear();
                txtTelefono.Clear();

                MessageBox.Show("Cliente agregado correctamente.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int idBuscado;
            if (int.TryParse(txtNombre.Text, out idBuscado))
            {
                using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
                {
                    var clientes = db.Clientes.Find(idBuscado);
                    if (clientes != null)
                    {
                        txtNombre.Text = clientes.Nombre;
                        txtTelefono.Text = clientes.Telefono;
                    }
                    else
                    {
                        MessageBox.Show("Cliente no encontrado.");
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
                    var cliente = db.Clientes.Find(idModificar);
                    if (cliente != null)
                    {
                        cliente.Nombre = txtNombre.Text;
                        cliente.Telefono = txtTelefono.Text;

                        db.SaveChanges();
                        cargarDatos();
                        MessageBox.Show("Cliente modificado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("Clinete no encontrado.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Ingrese un ID válido.");
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.cargarDatos();
        }

        public void cargarDatos()
        {
            using (TiendaRopaBenjamínEntities db = new TiendaRopaBenjamínEntities())
            {
                dgvClientes.DataSource = db.Clientes.ToList();
            }
        }
    }
}
