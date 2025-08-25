using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividad_1_7_NET
{
    public partial class MenuForm : Form
    {
        public MenuForm(String rol)
        {

            InitializeComponent();

            if (rol == "Administrador")
            {
                // Mostrar todos los botones
                btnClientes.Visible = true;
                btnProductos.Visible = true;
                btnVentas.Visible = true;
            }
            else if (rol == "Vendedor")
            {
                btnClientes.Visible = false;
                btnProductos.Visible = true;
                btnVentas.Visible = true;
            }
            else if (rol == "Normal")
            {
                btnClientes.Visible = false;
                btnProductos.Visible = false;
                btnVentas.Visible = true;
            }
        }
        
        private void btnProductos_Click_1(object sender, EventArgs e)
        {
            new Form3().Show();
        }

        private void btnVentas_Click_1(object sender, EventArgs e)
        {
            new Form4().Show();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new Form2().Show();
        }
    }

}
