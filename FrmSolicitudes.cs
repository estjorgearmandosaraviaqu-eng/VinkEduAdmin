
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmSolicitudes : Form
    {
        public FrmSolicitudes()
        {
            InitializeComponent();

            this.Load += FrmSolicitudes_Load;

            BtnBuscar.Click += BtnBuscar_Click;
            BtnActualizar.Click += BtnActualizar_Click;
            BtnVerDetalle.Click += BtnVerDetalle_Click;
        }

        private void FrmSolicitudes_Load(object sender, EventArgs e)
        {
            CargarSolicitudes("");
        }

        private void CargarSolicitudes(string buscar)
        {
            Conexion conexion = new Conexion();

            using (SqlConnection con = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT
                        R.Id_Registro,
                        P.Nombre + ' ' + P.Apellido AS Nombre,
                        P.CI,
                        T.Tipo,
                        R.Fecha_Ingreso,
                        A.Area,
                        R.Estado
                    FROM REGISTROS R
                    INNER JOIN PERSONAS P
                        ON R.Id_Persona = P.Id_Persona
                    INNER JOIN TIPOS_PARTICIPANTES T
                        ON R.Id_Tipo = T.Id_Tipo
                    LEFT JOIN PARTICIPANTES_AREAS PA
                        ON R.Id_Registro = PA.Id_Registro
                    LEFT JOIN AREAS A
                        ON PA.Id_Area = A.Id_Areas
                    WHERE P.Nombre LIKE @Buscar
                       OR P.Apellido LIKE @Buscar
                       OR P.CI LIKE @Buscar
                       OR T.Tipo LIKE @Buscar
                       OR R.Estado LIKE @Buscar
                       OR A.Area LIKE @Buscar
                    ORDER BY R.Fecha_Ingreso DESC";

                SqlCommand cmd = new SqlCommand(consulta, con);

                cmd.Parameters.AddWithValue(
                    "@Buscar",
                    "%" + buscar + "%"
                );

                try
                {
                    con.Open();

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    DgvSolicitudes.DataSource = tabla;

                    if (DgvSolicitudes.Columns.Contains("Id_Registro"))
                        DgvSolicitudes.Columns["Id_Registro"].Visible = false;

                    if (DgvSolicitudes.Columns.Contains("Nombre"))
                        DgvSolicitudes.Columns["Nombre"].HeaderText = "Nombre completo";

                    if (DgvSolicitudes.Columns.Contains("CI"))
                        DgvSolicitudes.Columns["CI"].HeaderText = "Carnet";

                    if (DgvSolicitudes.Columns.Contains("Tipo"))
                        DgvSolicitudes.Columns["Tipo"].HeaderText = "Tipo";

                    if (DgvSolicitudes.Columns.Contains("Fecha_Ingreso"))
                    {
                        DgvSolicitudes.Columns["Fecha_Ingreso"].HeaderText = "Fecha de ingreso";
                        DgvSolicitudes.Columns["Fecha_Ingreso"]
                            .DefaultCellStyle.Format = "dd/MM/yyyy";
                    }

                    if (DgvSolicitudes.Columns.Contains("Area"))
                        DgvSolicitudes.Columns["Area"].HeaderText = "Área de interés";

                    if (DgvSolicitudes.Columns.Contains("Estado"))
                        DgvSolicitudes.Columns["Estado"].HeaderText = "Estado";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al cargar las solicitudes: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarSolicitudes(TxtBuscar.Text.Trim());
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarSolicitudes(TxtBuscar.Text.Trim());
        }

        private void BtnVerDetalle_Click(object sender, EventArgs e)
        {
            if (DgvSolicitudes.CurrentRow == null)
            {
                MessageBox.Show(
                    "Selecciona una solicitud para ver sus detalles.",
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            int idRegistro = Convert.ToInt32(
                DgvSolicitudes.CurrentRow.Cells["Id_Registro"].Value
            );

            using (FrmDetalleSolicitud detalle =
                new FrmDetalleSolicitud(idRegistro))
            {
                detalle.ShowDialog();
            }

            CargarSolicitudes(TxtBuscar.Text.Trim());
        }
    }
}

