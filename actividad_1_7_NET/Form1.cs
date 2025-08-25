using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividad_1_7_NET
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();//Trim para evitar espacios
            string clave = txtContraseña .Text.Trim();//Trim es para espacios
            using (var context = new TiendaRopaBenjamínEntities())
            {
                var user = context.Usuarios
                    .FirstOrDefault(u => u.Usuario == usuario && u.Clave == clave);
                if (user != null)
                {
                    MessageBox.Show("Inicio de sesión exitoso");
                    MenuForm frm = new MenuForm(user.Rol); //asegurate que exista
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrecto");
                }

            }
        }



        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtContraseña.Text.Trim();

            using (var context = new TiendaRopaBenjamínEntities())
            {
                var user = context.Usuarios
                    .FirstOrDefault(u => u.Usuario == usuario && u.Clave == clave);

                if (user != null)
                {
                    MessageBox.Show("Inicio de sesión exitoso. Rol: " + user.Rol);

                    // Lógica de acceso según el rol
                    switch (user.Rol)
                    {
                        case "Administrador":
                            MenuForm menuAdmin = new MenuForm("Administrador");
                            menuAdmin.Show();
                            break;

                        case "Vendedor":
                            MenuForm menuVendedor = new MenuForm("Vendedor");
                            menuVendedor.Show();
                            break;

                        case "Normal":
                            MenuForm menuNormal = new MenuForm("Normal");
                            menuNormal.Show();
                            break;

                        default:
                            MessageBox.Show("Rol no válido.");
                            break;
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                }
            }
        }
    }
}
