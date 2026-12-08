
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace VinkEduAdmin
{
    public partial class FrmPanelAdmin : Form
    {
        private Form formularioActual;

        public FrmPanelAdmin()
        {
            InitializeComponent();

            this.Load += FrmPanelAdmin_Load;
        }

        // CARGAR INFORMACION DEL INICIO
        private void FrmPanelAdmin_Load(object sender, EventArgs e)
        {
            ActualizarDashboard();

            PnlModulo.Visible = false;
        }

        // ACTUALIZAR TODOS LOS DATOS DEL DASHBOARD
        private void ActualizarDashboard()
        {
            CargarTotalActivos();
            CargarGraficoParticipantes();
            CargarRegistrosRecientes();
            CargarSolicitudesPendientes();
            CargarTareasPendientes();
            CargarTareasCompletadas();
        }

        // TOTAL DE PARTICIPANTES ACTIVOS
        private void CargarTotalActivos()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT COUNT(*)
                        FROM REGISTROS
                        WHERE Estado = 'Aceptado'";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    LblNumeroActivos.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar participantes: " + ex.Message);
            }
        }

        // GRAFICO DE PARTICIPANTES ACTIVOS
        private void CargarGraficoParticipantes()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT T.Tipo, COUNT(*) AS Total
                        FROM REGISTROS R
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        WHERE R.Estado = 'Aceptado'
                        GROUP BY T.Tipo";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    Series serie = ChartParticipantes.Series[0];

                    serie.Points.Clear();
                    serie.ChartType = SeriesChartType.Pie;
                    serie.IsValueShownAsLabel = true;
                    serie.Label = "#PERCENT{P0}";
                    serie.LegendText = "#VALX";

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            string tipo = lector["Tipo"].ToString();
                            int total = Convert.ToInt32(lector["Total"]);

                            serie.Points.AddXY(tipo, total);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el gráfico: " + ex.Message);
            }
        }

        // REGISTROS RECIENTES
        private void CargarRegistrosRecientes()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT TOP 10
                            P.Nombre + ' ' + P.Apellido AS Nombre,
                            T.Tipo,
                            R.Fecha_Ingreso AS Fecha,
                            R.Estado
                        FROM REGISTROS R
                        INNER JOIN PERSONAS P
                            ON R.Id_Persona = P.Id_Persona
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        ORDER BY R.Fecha_Ingreso DESC";

                    SqlDataAdapter adaptador = new SqlDataAdapter(consulta, con);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    DgvRegistrosRecientes.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar registros recientes: " + ex.Message);
            }
        }


        // SOLICITUDES PENDIENTES
        private void CargarSolicitudesPendientes()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                SELECT COUNT(*)
                FROM REGISTROS
                WHERE Estado NOT IN ('Aceptado', 'Rechazado')";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    LblNumeroSolicitudes.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar solicitudes pendientes: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        // TAREAS PENDIENTES
        private void CargarTareasPendientes()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT COUNT(*)
                        FROM TAREAS
                        WHERE Estado = 'Pendiente'";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    LblNumeroTareasPendientes.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tareas pendientes: " + ex.Message);
            }
        }

        // TAREAS COMPLETADAS
        private void CargarTareasCompletadas()
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT COUNT(*)
                        FROM TAREAS
                        WHERE Estado = 'Completada'";

                    SqlCommand cmd = new SqlCommand(consulta, con);

                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    LblNumeroTareasCompletadas.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tareas completadas: " + ex.Message);
            }
        }

        // CERRAR MODULO ACTUAL
        private void CerrarModuloActual()
        {
            if (formularioActual != null)
            {
                PnlModulo.Controls.Remove(formularioActual);

                formularioActual.Close();
                formularioActual.Dispose();

                formularioActual = null;
            }
        }

        // ABRIR MODULO
        private void AbrirModulo(Form formulario)
        {
            CerrarModuloActual();

            formularioActual = formulario;

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            PnlModulo.Controls.Add(formulario);

            PnlModulo.Visible = true;
            PnlModulo.BringToFront();

            formulario.Show();
        }

        // BOTON INICIO
        private void BtnInicio_Click_1(object sender, EventArgs e)
        {
            CerrarModuloActual();

            PnlModulo.Visible = false;

            foreach (Control control in PnlContenido.Controls)
            {
                if (control != PnlModulo)
                {
                    control.Visible = true;
                    control.BringToFront();
                }
            }

            PnlModulo.SendToBack();

            // ACTUALIZAR ESTADISTICAS AL VOLVER A INICIO
            ActualizarDashboard();
        }

        // BOTON SOLICITUDES
        private void BtnSolicitudes_Click(object sender, EventArgs e)
        {
            FrmSolicitudes solicitudes = new FrmSolicitudes();

            AbrirModulo(solicitudes);
        }
        // BOTÓN PARTICIPANTES
        private void BtnParticipantes_Click(object sender, EventArgs e)
        {
            FrmParticipantes participantes = new FrmParticipantes();

            AbrirModulo(participantes);
        }
        private void BtnTareas_Click(object sender, EventArgs e)
        {
            FrmAreas areas = new FrmAreas();
            AbrirModulo(areas);
        }
        private void BtnSeguimiento_Click(object sender, EventArgs e)
        {
            FrmSeguimiento seguimiento = new FrmSeguimiento();
            AbrirModulo(seguimiento);
        }
        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();

            this.Close();
        }
        // EVENTOS DEL DISEÑADOR
        private void PnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PnlContenido_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LblDescripcionInicio_Click(object sender, EventArgs e)
        {

        }

        private void PnlGraficoParticipantes_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

