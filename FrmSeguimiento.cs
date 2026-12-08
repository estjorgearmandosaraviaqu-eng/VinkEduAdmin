
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace VinkEduAdmin
{
    public partial class FrmSeguimiento : Form
    {
        private bool cargando = false;

        public FrmSeguimiento()
        {
            InitializeComponent();

            Load += FrmSeguimiento_Load;
            CmbParticipante.SelectedIndexChanged += CmbParticipante_SelectedIndexChanged;
            BtnGuardar.Click += BtnGuardar_Click;
            BtnLimpiar.Click += BtnLimpiar_Click;
        }

        private void FrmSeguimiento_Load(object sender, EventArgs e)
        {
            CargarOpciones();
            CargarParticipantes();
        }

        // =====================================
        // CARGAR OPCIONES DE LOS COMBOBOX
        // =====================================

        private void CargarOpciones()
        {
            CmbDesempeno.Items.Clear();
            CmbDesempeno.Items.Add("Excelente");
            CmbDesempeno.Items.Add("Bueno");
            CmbDesempeno.Items.Add("Regular");
            CmbDesempeno.Items.Add("Necesita mejorar");

            CmbParticipacion.Items.Clear();
            CmbParticipacion.Items.Add("Alta");
            CmbParticipacion.Items.Add("Media");
            CmbParticipacion.Items.Add("Baja");

            CmbDesempeno.SelectedIndex = -1;
            CmbParticipacion.SelectedIndex = -1;
        }

        // =====================================
        // CARGAR PARTICIPANTES ACEPTADOS
        // =====================================

        private void CargarParticipantes()
        {
            try
            {
                cargando = true;

                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT
                            R.Id_Registro,
                            P.Nombre + ' ' + P.Apellido
                                + ' - ' + T.Tipo AS Participante,
                            T.Tipo
                        FROM REGISTROS R
                        INNER JOIN PERSONAS P
                            ON R.Id_Persona = P.Id_Persona
                        INNER JOIN TIPOS_PARTICIPANTES T
                            ON R.Id_Tipo = T.Id_Tipo
                        WHERE R.Estado = 'Aceptado'
                        ORDER BY P.Nombre, P.Apellido";

                    DataTable tabla = new DataTable();

                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, con))
                    {
                        adaptador.Fill(tabla);
                    }

                    CmbParticipante.DataSource = tabla;
                    CmbParticipante.DisplayMember = "Participante";
                    CmbParticipante.ValueMember = "Id_Registro";
                    CmbParticipante.SelectedIndex = -1;
                }

                cargando = false;
                LblTipoParticipante.Text = "Tipo: -";
                DgvSeguimientos.DataSource = null;
            }
            catch (Exception ex)
            {
                cargando = false;

                MessageBox.Show(
                    "Error al cargar participantes: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================
        // SELECCIONAR PARTICIPANTE
        // =====================================

        private void CmbParticipante_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cargando)
                return;

            if (CmbParticipante.SelectedIndex >= 0)
            {
                DataRowView fila =
                    CmbParticipante.SelectedItem as DataRowView;

                if (fila != null)
                {
                    LblTipoParticipante.Text =
                        "Tipo: " + fila["Tipo"].ToString();

                    CargarHistorial();
                }
            }
        }

        // =====================================
        // CARGAR HISTORIAL
        // =====================================

        private void CargarHistorial()
        {
            if (CmbParticipante.SelectedValue == null ||
                CmbParticipante.SelectedValue is DataRowView)
                return;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        SELECT
                            Id_Seguimiento,
                            Fecha_Seguimiento,
                            Desempeño,
                            Avances,
                            Participacion,
                            Observaciones,
                            Responsable_Seguimiento
                        FROM SEGUIMIENTOS_FUNCIONES
                        WHERE Id_Registro = @IdRegistro
                        ORDER BY Fecha_Seguimiento DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@IdRegistro",
                            Convert.ToInt32(CmbParticipante.SelectedValue)
                        );

                        DataTable tabla = new DataTable();

                        using (SqlDataAdapter adaptador =
                            new SqlDataAdapter(cmd))
                        {
                            adaptador.Fill(tabla);
                        }

                        DgvSeguimientos.DataSource = tabla;
                    }
                }

                if (DgvSeguimientos.Columns.Contains("Id_Seguimiento"))
                {
                    DgvSeguimientos.Columns["Id_Seguimiento"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar el historial: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================
        // GUARDAR SEGUIMIENTO
        // =====================================

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (CmbParticipante.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona un participante.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtResponsable.Text))
            {
                MessageBox.Show("Ingresa el nombre del responsable.");
                TxtResponsable.Focus();
                return;
            }

            if (CmbDesempeno.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona el desempeño.");
                return;
            }

            if (CmbParticipacion.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona el nivel de participación.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtAvances.Text))
            {
                MessageBox.Show("Describe los avances del participante.");
                TxtAvances.Focus();
                return;
            }

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection con = conexion.ObtenerConexion())
                {
                    con.Open();

                    string consulta = @"
                        INSERT INTO SEGUIMIENTOS_FUNCIONES
                        (
                            Id_Registro,
                            Fecha_Seguimiento,
                            Desempeño,
                            Avances,
                            Participacion,
                            Observaciones,
                            Responsable_Seguimiento
                        )
                        VALUES
                        (
                            @IdRegistro,
                            @Fecha,
                            @Desempeno,
                            @Avances,
                            @Participacion,
                            @Observaciones,
                            @Responsable
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@IdRegistro",
                            Convert.ToInt32(CmbParticipante.SelectedValue)
                        );

                        cmd.Parameters.AddWithValue(
                            "@Fecha",
                            DtpFecha.Value.Date
                        );

                        cmd.Parameters.AddWithValue(
                            "@Desempeno",
                            CmbDesempeno.Text
                        );

                        cmd.Parameters.AddWithValue(
                            "@Avances",
                            TxtAvances.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@Participacion",
                            CmbParticipacion.Text
                        );

                        cmd.Parameters.AddWithValue(
                            "@Observaciones",
                            string.IsNullOrWhiteSpace(TxtObservaciones.Text)
                            ? (object)DBNull.Value
                            : TxtObservaciones.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@Responsable",
                            TxtResponsable.Text.Trim()
                        );

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Seguimiento registrado correctamente.",
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarCampos();
                CargarHistorial();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar el seguimiento: " + ex.Message,
                    "VinkEdu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =====================================
        // LIMPIAR CAMPOS
        // =====================================

        private void LimpiarCampos()
        {
            DtpFecha.Value = DateTime.Today;
            TxtResponsable.Clear();
            CmbDesempeno.SelectedIndex = -1;
            CmbParticipacion.SelectedIndex = -1;
            TxtAvances.Clear();
            TxtObservaciones.Clear();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
