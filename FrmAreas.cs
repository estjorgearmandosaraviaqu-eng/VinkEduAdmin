
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmAreas : Form
    {
        private bool cargando = false;

        public FrmAreas()
        {
            InitializeComponent();

            Load += FrmAreas_Load;
            BtnActualizar.Click += BtnActualizar_Click;
            CmbAreas.SelectedIndexChanged += CmbAreas_SelectedIndexChanged;
        }

        private void FrmAreas_Load(object sender, EventArgs e)
        {
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            try
            {
                cargando = true;

                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    // Cargar las cinco áreas
                    string consultaAreas = @"
                        SELECT Id_Areas, Area
                        FROM AREAS
                        ORDER BY Id_Areas";

                    DataTable tablaAreas = new DataTable();

                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(consultaAreas, con))
                    {
                        adaptador.Fill(tablaAreas);
                    }

                    CmbAreas.DataSource = tablaAreas;
                    CmbAreas.DisplayMember = "Area";
                    CmbAreas.ValueMember = "Id_Areas";

                    // Contar participantes aceptados por área
                    string consultaConteo = @"
                        SELECT
                            A.Area,
                            COUNT(R.Id_Registro) AS Total
                        FROM AREAS A
                        LEFT JOIN PARTICIPANTES_AREAS PA
                            ON A.Id_Areas = PA.Id_Area
                        LEFT JOIN REGISTROS R
                            ON PA.Id_Registro = R.Id_Registro
                            AND R.Estado = 'Aceptado'
                        GROUP BY A.Area";

                    using (SqlCommand cmd =
                        new SqlCommand(consultaConteo, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string area = reader["Area"].ToString();
                            string cantidad = reader["Total"].ToString();

                            switch (area)
                            {
                                case "Educación integral inclusiva":
                                    LblCantEducacion.Text =
                                        cantidad + " participantes";
                                    break;

                                case "Prevención de toda Forma de Violencia":
                                    LblCantViolencia.Text =
                                        cantidad + " participantes";
                                    break;

                                case "Cuidado del medio ambiente y protección de animales":
                                    LblCantAmbiente.Text =
                                        cantidad + " participantes";
                                    break;

                                case "Apoyo al emprendimiento":
                                    LblCantEmprendimiento.Text =
                                        cantidad + " participantes";
                                    break;

                                case "Asesoría Legal":
                                    LblCantLegal.Text =
                                        cantidad + " participantes";
                                    break;
                            }
                        }
                    }
                }

                cargando = false;

                if (CmbAreas.SelectedIndex >= 0)
                {
                    CargarParticipantes();
                }
            }
            catch (Exception ex)
            {
                cargando = false;

                MessageBox.Show(
                    "Error al cargar las áreas: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CargarParticipantes()
        {
            if (CmbAreas.SelectedValue == null ||
                CmbAreas.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT
                            R.Id_Registro,
                            P.Nombre + ' ' + P.Apellido AS Participante,
                            P.CI,
                            T.Tipo,
                            C.Universidad,
                            C.Carrera,
                            R.Fecha_Ingreso
                        FROM REGISTROS R
                        INNER JOIN PERSONAS P
                            ON R.Id_Persona = P.Id_Persona
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        LEFT JOIN CURRICULUMS C
                            ON P.Id_Persona = C.Id_Persona
                        INNER JOIN PARTICIPANTES_AREAS PA
                            ON R.Id_Registro = PA.Id_Registro
                        WHERE PA.Id_Area = @IdArea
                        AND R.Estado = 'Aceptado'
                        ORDER BY P.Nombre";

                    using (SqlCommand cmd =
                        new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@IdArea",
                            CmbAreas.SelectedValue
                        );

                        DataTable tabla = new DataTable();

                        using (SqlDataAdapter adaptador =
                            new SqlDataAdapter(cmd))
                        {
                            adaptador.Fill(tabla);
                        }

                        DgvAreas.DataSource = tabla;
                    }
                }

                if (DgvAreas.Columns.Contains("Id_Registro"))
                {
                    DgvAreas.Columns["Id_Registro"].Visible = false;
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

        private void CmbAreas_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!cargando)
            {
                CargarParticipantes();
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatosIniciales();
        }
    }
}

