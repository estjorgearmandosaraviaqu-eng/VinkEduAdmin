using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmAutorizacion : Form
    {
        private int idRegistro;

        public FrmAutorizacion(int id)
        {
            InitializeComponent();

            idRegistro = id;

            this.Load += FrmAutorizacion_Load;
            BtnCerrar.Click += BtnCerrar_Click;
        }

        private void FrmAutorizacion_Load(object sender, EventArgs e)
        {
            CargarAutorizacion();
        }

        private void CargarAutorizacion()
        {
            Conexion conexion = new Conexion();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT
                        Nombre_Responsable,
                        CI_Responsable,
                        Parentesco,
                        Telefono_Responsable,
                        Fecha_Autorizacion
                    FROM AUTORIZACIONES
                    WHERE Id_Registro = @IdRegistro";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);

                try
                {
                    con.Open();

                    SqlDataReader lector = cmd.ExecuteReader();

                    if (lector.Read())
                    {
                        TxtNombreResponsable.Text =
                            lector["Nombre_Responsable"].ToString();

                        TxtCIResponsable.Text =
                            lector["CI_Responsable"].ToString();

                        TxtParentesco.Text =
                            lector["Parentesco"].ToString();

                        TxtTelefonoResponsable.Text =
                            lector["Telefono_Responsable"].ToString();

                        TxtFechaAutorizacion.Text =
                            Convert.ToDateTime(lector["Fecha_Autorizacion"])
                            .ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Esta solicitud no tiene una autorización registrada.",
                            "VinkEdu",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.Close();
                    }

                    lector.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al cargar la autorización: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    this.Close();
                }
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}