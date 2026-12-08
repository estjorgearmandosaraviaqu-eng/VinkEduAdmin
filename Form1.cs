using Microsoft.VisualBasic.Logging;
using System;
using System.CodeDom;
using System.Collections;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VinkEduAdmin
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (var con = conexion.ObtenerConexion())
                {
                    con.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        private void BtnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string contrasena = TxtContrasena.Text;

            if (usuario == "admin.jorge" && contrasena == "unifranz2026")
            {
                MessageBox.Show(
                    "Bienvenido al sistema VinkEdu",
                    "Acceso correcto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                FrmPanelAdmin panel = new FrmPanelAdmin();
                panel.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                TxtContrasena.Clear();
                TxtContrasena.Focus();
            }
        }
    }
}
