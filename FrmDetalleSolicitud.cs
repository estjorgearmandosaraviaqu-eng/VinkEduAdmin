
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmDetalleSolicitud : Form
    {
        private int idRegistro;

        public FrmDetalleSolicitud(int id)
        {
            InitializeComponent();

            idRegistro = id;

            CmbEstado.Items.Add("Nuevo");
            CmbEstado.Items.Add("Pendiente de contacto");
            CmbEstado.Items.Add("Contactado");
            CmbEstado.Items.Add("En evaluación");
            CmbEstado.Items.Add("Aceptado");
            CmbEstado.Items.Add("Rechazado");

            this.Load += FrmDetalleSolicitud_Load;
            BtnGuardarEstado.Click += BtnGuardarEstado_Click;
            BtnCerrar.Click += BtnCerrar_Click;
            BtnVerAutorizacion.Click += BtnVerAutorizacion_Click;
        }

        private void FrmDetalleSolicitud_Load(object sender, EventArgs e)
        {
            CargarDetalle();
        }

        private void CargarDetalle()
        {
            Conexion conexion = new Conexion();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT
                        P.Nombre,
                        P.Apellido,
                        P.CI,
                        P.Telefono,
                        P.Correo,
                        P.Fecha_Nacimiento,
                        T.Tipo,
                        C.Universidad,
                        C.Carrera,
                        C.Nivel,
                        C.Habilidades,
                        R.Fecha_Ingreso,
                        R.Estado
                    FROM REGISTROS R
                    INNER JOIN PERSONAS P
                        ON R.Id_Persona = P.Id_Persona
                    INNER JOIN TIPOS_PARTICIPANTES T
                        ON R.Id_Tipo = T.Id_Tipo
                    LEFT JOIN CURRICULUMS C
                        ON P.Id_Persona = C.Id_Persona
                    WHERE R.Id_Registro = @IdRegistro";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);

                try
                {
                    con.Open();

                    SqlDataReader lector = cmd.ExecuteReader();

                    if (lector.Read())
                    {
                        TxtNombre.Text = lector["Nombre"].ToString();
                        TxtApellido.Text = lector["Apellido"].ToString();
                        TxtCI.Text = lector["CI"].ToString();
                        TxtTelefono.Text = lector["Telefono"].ToString();
                        TxtCorreo.Text = lector["Correo"].ToString();

                        TxtFechaNacimiento.Text =
                            Convert.ToDateTime(lector["Fecha_Nacimiento"])
                            .ToString("dd/MM/yyyy");

                        TxtTipo.Text = lector["Tipo"].ToString();
                        TxtUniversidad.Text = lector["Universidad"].ToString();
                        TxtCarrera.Text = lector["Carrera"].ToString();
                        TxtNivel.Text = lector["Nivel"].ToString();
                        TxtHabilidades.Text = lector["Habilidades"].ToString();

                        TxtFechaIngreso.Text =
                            Convert.ToDateTime(lector["Fecha_Ingreso"])
                            .ToString("dd/MM/yyyy");

                        string estado = lector["Estado"].ToString();

                        if (CmbEstado.Items.Contains(estado))
                        {
                            CmbEstado.SelectedItem = estado;
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la solicitud.");
                        this.Close();
                    }

                    lector.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al cargar los datos: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void BtnGuardarEstado_Click(object sender, EventArgs e)
        {
            if (CmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un estado.");
                return;
            }

            Conexion conexion = new Conexion();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE REGISTROS
                    SET Estado = @Estado
                    WHERE Id_Registro = @IdRegistro";

                SqlCommand cmd = new SqlCommand(consulta, con);

                cmd.Parameters.AddWithValue(
                    "@Estado",
                    CmbEstado.SelectedItem.ToString());

                cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);

                try
                {
                    con.Open();

                    int resultado = cmd.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show(
                            "El estado se actualizó correctamente.",
                            "VinkEdu",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la solicitud.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al actualizar el estado: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void BtnVerAutorizacion_Click(object sender, EventArgs e)
        {
            FrmAutorizacion formulario = new FrmAutorizacion(idRegistro);
            formulario.ShowDialog();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LblFechaNacimiento_Click(object sender, EventArgs e)
        {

        }
    }
}
