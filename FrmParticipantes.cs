
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmParticipantes : Form
    {
        public FrmParticipantes()
        {
            InitializeComponent();

            BtnActualizar.Click += BtnActualizar_Click;
            TxtBuscar.TextChanged += TxtBuscar_TextChanged;
            Load += FrmParticipantes_Load;
        }

        private void FrmParticipantes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    // Cargar cantidades
                    string consultaTotales = @"
                        SELECT
                            COUNT(*) AS Total,
                            SUM(CASE WHEN T.Tipo = 'Voluntario'
                                THEN 1 ELSE 0 END) AS Voluntarios,
                            SUM(CASE WHEN T.Tipo = 'Pasante'
                                THEN 1 ELSE 0 END) AS Pasantes
                        FROM REGISTROS R
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        WHERE R.Estado = 'Aceptado'";

                    using (SqlCommand cmd = new SqlCommand(consultaTotales, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            LblCantidadActivos.Text =
                                reader["Total"].ToString();

                            LblCantidadVoluntarios.Text =
                                reader["Voluntarios"] == DBNull.Value
                                ? "0" : reader["Voluntarios"].ToString();

                            LblCantidadPasantes.Text =
                                reader["Pasantes"] == DBNull.Value
                                ? "0" : reader["Pasantes"].ToString();
                        }
                    }

                    // Cargar participantes
                    string consulta = @"
                        SELECT
                            R.Id_Registro,
                            P.Nombre + ' ' + P.Apellido AS Participante,
                            P.CI,
                            T.Tipo,
                            C.Universidad,
                            C.Carrera,
                            A.Area,
                            R.Fecha_Ingreso
                        FROM REGISTROS R
                        INNER JOIN PERSONAS P
                            ON R.Id_Persona = P.Id_Persona
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        LEFT JOIN CURRICULUMS C
                            ON P.Id_Persona = C.Id_Persona
                        LEFT JOIN PARTICIPANTES_AREAS PA
                            ON R.Id_Registro = PA.Id_Registro
                        LEFT JOIN AREAS A
                            ON PA.Id_Area = A.Id_Areas
                        WHERE R.Estado = 'Aceptado'
                        AND (
                            @Buscar = ''
                            OR P.Nombre LIKE @Buscar
                            OR P.Apellido LIKE @Buscar
                            OR P.CI LIKE @Buscar
                            OR T.Tipo LIKE @Buscar
                            OR C.Universidad LIKE @Buscar
                            OR C.Carrera LIKE @Buscar
                            OR A.Area LIKE @Buscar
                        )
                        ORDER BY R.Id_Registro DESC";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Buscar",
                            "%" + TxtBuscar.Text.Trim() + "%"
                        );

                        DataTable tabla = new DataTable();

                        using (SqlDataAdapter adaptador =
                            new SqlDataAdapter(cmd))
                        {
                            adaptador.Fill(tabla);
                        }

                        DgvParticipantes.DataSource = tabla;
                    }
                }

                if (DgvParticipantes.Columns.Contains("Id_Registro"))
                {
                    DgvParticipantes.Columns["Id_Registro"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar participantes: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
