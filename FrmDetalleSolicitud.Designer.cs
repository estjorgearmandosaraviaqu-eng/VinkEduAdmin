namespace VinkEduAdmin
{
    partial class FrmDetalleSolicitud
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label LblNivel;
            Label LblHabilidades;

            PnlEncabezado = new Panel();
            LblTitulo = new Label();
            PnlDatosPersonales = new Panel();
            LblFechaNacimiento = new Label();
            TxtCorreo = new TextBox();
            LblCorreo = new Label();
            TxtTelefono = new TextBox();
            LblTelefono = new Label();
            TxtCI = new TextBox();
            LblCI = new Label();
            LblApellido = new Label();
            TxtNombre = new TextBox();
            LblNombre = new Label();
            LblDatosPersonales = new Label();
            PnlInformacion = new Panel();
            TxtHabilidades = new TextBox();
            TxtNivel = new TextBox();
            TxtCarrera = new TextBox();
            LblCarrera = new Label();
            TxtUniversidad = new TextBox();
            LblUniversidad = new Label();
            TxtTipo = new TextBox();
            LblTipo = new Label();
            LblInformacion = new Label();
            PnlSolicitud = new Panel();
            CmbEstado = new ComboBox();
            LblEstado = new Label();
            TxtFechaIngreso = new TextBox();
            LblFechaIngreso = new Label();
            LblSolicitud = new Label();
            BtnCerrar = new Button();
            BtnGuardarEstado = new Button();
            BtnVerAutorizacion = new Button();
            LblNivel = new Label();
            LblHabilidades = new Label();
            TxtFechaNacimiento = new TextBox();
            TxtApellido = new TextBox();
            PnlEncabezado.SuspendLayout();
            PnlDatosPersonales.SuspendLayout();
            PnlInformacion.SuspendLayout();
            PnlSolicitud.SuspendLayout();
            SuspendLayout();
            // 
            // LblNivel
            // 
            LblNivel.BackColor = Color.Transparent;
            LblNivel.ForeColor = Color.DimGray;
            LblNivel.Location = new Point(20, 110);
            LblNivel.Name = "LblNivel";
            LblNivel.Size = new Size(150, 20);
            LblNivel.TabIndex = 9;
            LblNivel.Text = "Nivel académico";
            // 
            // LblHabilidades
            // 
            LblHabilidades.BackColor = Color.Transparent;
            LblHabilidades.ForeColor = Color.DimGray;
            LblHabilidades.Location = new Point(270, 110);
            LblHabilidades.Name = "LblHabilidades";
            LblHabilidades.Size = new Size(150, 20);
            LblHabilidades.TabIndex = 11;
            LblHabilidades.Text = "Habilidad";
            // 
            // PnlEncabezado
            // 
            PnlEncabezado.BackColor = Color.DarkGreen;
            PnlEncabezado.Controls.Add(LblTitulo);
            PnlEncabezado.Location = new Point(0, 0);
            PnlEncabezado.Name = "PnlEncabezado";
            PnlEncabezado.Size = new Size(850, 90);
            PnlEncabezado.TabIndex = 0;
            // 
            // LblTitulo
            // 
            LblTitulo.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(25, 20);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(400, 45);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Detalle de solicitud";
            // 
            // PnlDatosPersonales
            // 
            PnlDatosPersonales.BackColor = Color.Honeydew;
            PnlDatosPersonales.Controls.Add(TxtFechaNacimiento);
            PnlDatosPersonales.Controls.Add(LblFechaNacimiento);
            PnlDatosPersonales.Controls.Add(TxtCorreo);
            PnlDatosPersonales.Controls.Add(LblCorreo);
            PnlDatosPersonales.Controls.Add(TxtTelefono);
            PnlDatosPersonales.Controls.Add(LblTelefono);
            PnlDatosPersonales.Controls.Add(TxtCI);
            PnlDatosPersonales.Controls.Add(LblCI);
            PnlDatosPersonales.Controls.Add(TxtApellido);
            PnlDatosPersonales.Controls.Add(LblApellido);
            PnlDatosPersonales.Controls.Add(TxtNombre);
            PnlDatosPersonales.Controls.Add(LblNombre);
            PnlDatosPersonales.Controls.Add(LblDatosPersonales);
            PnlDatosPersonales.Location = new Point(25, 109);
            PnlDatosPersonales.Name = "PnlDatosPersonales";
            PnlDatosPersonales.Size = new Size(785, 221);
            PnlDatosPersonales.TabIndex = 1;
            // 
            // TxtFechaNacimiento
            // 
            TxtFechaNacimiento.BackColor = Color.White;
            TxtFechaNacimiento.Location = new Point(480, 43);
            TxtFechaNacimiento.Name = "TxtFechaNacimiento";
            TxtFechaNacimiento.ReadOnly = true;
            TxtFechaNacimiento.Size = new Size(250, 27);
            TxtFechaNacimiento.TabIndex = 13;
            // 
            // LblFechaNacimiento
            // 
            LblFechaNacimiento.AutoSize = true;
            LblFechaNacimiento.BackColor = Color.Transparent;
            LblFechaNacimiento.ForeColor = Color.DimGray;
            LblFechaNacimiento.Location = new Point(480, 20);
            LblFechaNacimiento.Name = "LblFechaNacimiento";
            LblFechaNacimiento.Size = new Size(146, 20);
            LblFechaNacimiento.TabIndex = 12;
            LblFechaNacimiento.Text = "Fecha de nacimiento";
            LblFechaNacimiento.Click += LblFechaNacimiento_Click;
            // 
            // TxtCorreo
            // 
            TxtCorreo.BackColor = Color.White;
            TxtCorreo.Location = new Point(480, 160);
            TxtCorreo.Name = "TxtCorreo";
            TxtCorreo.ReadOnly = true;
            TxtCorreo.Size = new Size(250, 27);
            TxtCorreo.TabIndex = 11;
            // 
            // LblCorreo
            // 
            LblCorreo.Font = new Font("Segoe UI", 9F);
            LblCorreo.ForeColor = Color.DimGray;
            LblCorreo.Location = new Point(480, 137);
            LblCorreo.Name = "LblCorreo";
            LblCorreo.Size = new Size(180, 20);
            LblCorreo.TabIndex = 10;
            LblCorreo.Text = "Correo electrónico";
            // 
            // TxtTelefono
            // 
            TxtTelefono.BackColor = Color.White;
            TxtTelefono.Location = new Point(270, 160);
            TxtTelefono.Name = "TxtTelefono";
            TxtTelefono.ReadOnly = true;
            TxtTelefono.Size = new Size(180, 27);
            TxtTelefono.TabIndex = 9;
            // 
            // LblTelefono
            // 
            LblTelefono.Font = new Font("Segoe UI", 9F);
            LblTelefono.ForeColor = Color.DimGray;
            LblTelefono.Location = new Point(270, 137);
            LblTelefono.Name = "LblTelefono";
            LblTelefono.Size = new Size(100, 20);
            LblTelefono.TabIndex = 8;
            LblTelefono.Text = "Teléfono";
            // 
            // TxtCI
            // 
            TxtCI.BackColor = Color.White;
            TxtCI.Location = new Point(20, 160);
            TxtCI.Name = "TxtCI";
            TxtCI.ReadOnly = true;
            TxtCI.Size = new Size(220, 27);
            TxtCI.TabIndex = 7;
            // 
            // LblCI
            // 
            LblCI.Font = new Font("Segoe UI", 9F);
            LblCI.ForeColor = Color.DimGray;
            LblCI.Location = new Point(20, 137);
            LblCI.Name = "LblCI";
            LblCI.Size = new Size(150, 20);
            LblCI.TabIndex = 6;
            LblCI.Text = "Carnet de identidad";
            // 
            // TxtApellido
            // 
            TxtApellido.BackColor = Color.White;
            TxtApellido.Location = new Point(390, 100);
            TxtApellido.Name = "TxtApellido";
            TxtApellido.ReadOnly = true;
            TxtApellido.Size = new Size(340, 27);
            TxtApellido.TabIndex = 5;
            // 
            // LblApellido
            // 
            LblApellido.AutoSize = true;
            LblApellido.ForeColor = Color.DimGray;
            LblApellido.Location = new Point(390, 77);
            LblApellido.Name = "LblApellido";
            LblApellido.Size = new Size(66, 20);
            LblApellido.TabIndex = 4;
            LblApellido.Text = "Apellido";
            // 
            // TxtNombre
            // 
            TxtNombre.BackColor = Color.White;
            TxtNombre.Location = new Point(20, 100);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.ReadOnly = true;
            TxtNombre.Size = new Size(340, 27);
            TxtNombre.TabIndex = 3;
            // 
            // LblNombre
            // 
            LblNombre.Font = new Font("Segoe UI", 9F);
            LblNombre.ForeColor = Color.DimGray;
            LblNombre.Location = new Point(20, 77);
            LblNombre.Name = "LblNombre";
            LblNombre.Size = new Size(100, 20);
            LblNombre.TabIndex = 2;
            LblNombre.Text = "Nombre";
            // 
            // LblDatosPersonales
            // 
            LblDatosPersonales.BackColor = Color.Transparent;
            LblDatosPersonales.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDatosPersonales.ForeColor = Color.DarkGreen;
            LblDatosPersonales.Location = new Point(20, 10);
            LblDatosPersonales.Name = "LblDatosPersonales";
            LblDatosPersonales.Size = new Size(300, 30);
            LblDatosPersonales.TabIndex = 0;
            LblDatosPersonales.Text = "Datos personales";
            // 
            // PnlInformacion
            // 
            PnlInformacion.BackColor = Color.Honeydew;
            PnlInformacion.Controls.Add(TxtHabilidades);
            PnlInformacion.Controls.Add(LblHabilidades);
            PnlInformacion.Controls.Add(TxtNivel);
            PnlInformacion.Controls.Add(LblNivel);
            PnlInformacion.Controls.Add(TxtCarrera);
            PnlInformacion.Controls.Add(LblCarrera);
            PnlInformacion.Controls.Add(TxtUniversidad);
            PnlInformacion.Controls.Add(LblUniversidad);
            PnlInformacion.Controls.Add(TxtTipo);
            PnlInformacion.Controls.Add(LblTipo);
            PnlInformacion.Controls.Add(LblInformacion);
            PnlInformacion.Location = new Point(25, 323);
            PnlInformacion.Name = "PnlInformacion";
            PnlInformacion.Size = new Size(785, 171);
            PnlInformacion.TabIndex = 2;
            // 
            // TxtHabilidades
            // 
            TxtHabilidades.BackColor = Color.White;
            TxtHabilidades.Location = new Point(270, 133);
            TxtHabilidades.Name = "TxtHabilidades";
            TxtHabilidades.ReadOnly = true;
            TxtHabilidades.Size = new Size(460, 27);
            TxtHabilidades.TabIndex = 12;
            // 
            // TxtNivel
            // 
            TxtNivel.BackColor = Color.White;
            TxtNivel.Location = new Point(20, 133);
            TxtNivel.Name = "TxtNivel";
            TxtNivel.ReadOnly = true;
            TxtNivel.Size = new Size(220, 27);
            TxtNivel.TabIndex = 10;
            // 
            // TxtCarrera
            // 
            TxtCarrera.BackColor = Color.White;
            TxtCarrera.Location = new Point(520, 73);
            TxtCarrera.Name = "TxtCarrera";
            TxtCarrera.ReadOnly = true;
            TxtCarrera.Size = new Size(210, 27);
            TxtCarrera.TabIndex = 8;
            // 
            // LblCarrera
            // 
            LblCarrera.BackColor = Color.Transparent;
            LblCarrera.ForeColor = Color.DimGray;
            LblCarrera.Location = new Point(520, 50);
            LblCarrera.Name = "LblCarrera";
            LblCarrera.Size = new Size(100, 20);
            LblCarrera.TabIndex = 7;
            LblCarrera.Text = "Carrera";
            // 
            // TxtUniversidad
            // 
            TxtUniversidad.BackColor = Color.White;
            TxtUniversidad.Location = new Point(270, 73);
            TxtUniversidad.Name = "TxtUniversidad";
            TxtUniversidad.ReadOnly = true;
            TxtUniversidad.Size = new Size(220, 27);
            TxtUniversidad.TabIndex = 6;
            // 
            // LblUniversidad
            // 
            LblUniversidad.BackColor = Color.Transparent;
            LblUniversidad.ForeColor = Color.DimGray;
            LblUniversidad.Location = new Point(270, 50);
            LblUniversidad.Name = "LblUniversidad";
            LblUniversidad.Size = new Size(150, 20);
            LblUniversidad.TabIndex = 5;
            LblUniversidad.Text = "Universidad";
            // 
            // TxtTipo
            // 
            TxtTipo.BackColor = Color.White;
            TxtTipo.Location = new Point(20, 73);
            TxtTipo.Name = "TxtTipo";
            TxtTipo.ReadOnly = true;
            TxtTipo.Size = new Size(220, 27);
            TxtTipo.TabIndex = 4;
            // 
            // LblTipo
            // 
            LblTipo.BackColor = Color.Transparent;
            LblTipo.ForeColor = Color.DimGray;
            LblTipo.Location = new Point(20, 50);
            LblTipo.Name = "LblTipo";
            LblTipo.Size = new Size(180, 20);
            LblTipo.TabIndex = 1;
            LblTipo.Text = "Tipo de participante";
            // 
            // LblInformacion
            // 
            LblInformacion.AutoSize = true;
            LblInformacion.BackColor = Color.Transparent;
            LblInformacion.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblInformacion.ForeColor = Color.DarkGreen;
            LblInformacion.Location = new Point(20, 10);
            LblInformacion.Name = "LblInformacion";
            LblInformacion.Size = new Size(322, 31);
            LblInformacion.TabIndex = 0;
            LblInformacion.Text = "Información del participante";
            // 
            // PnlSolicitud
            // 
            PnlSolicitud.BackColor = Color.Honeydew;
            PnlSolicitud.Controls.Add(CmbEstado);
            PnlSolicitud.Controls.Add(LblEstado);
            PnlSolicitud.Controls.Add(TxtFechaIngreso);
            PnlSolicitud.Controls.Add(LblFechaIngreso);
            PnlSolicitud.Controls.Add(LblSolicitud);
            PnlSolicitud.Location = new Point(25, 489);
            PnlSolicitud.Name = "PnlSolicitud";
            PnlSolicitud.Size = new Size(785, 116);
            PnlSolicitud.TabIndex = 3;
            // 
            // CmbEstado
            // 
            CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbEstado.FormattingEnabled = true;
            CmbEstado.Location = new Point(320, 73);
            CmbEstado.Name = "CmbEstado";
            CmbEstado.Size = new Size(250, 28);
            CmbEstado.TabIndex = 7;
            // 
            // LblEstado
            // 
            LblEstado.BackColor = Color.Transparent;
            LblEstado.ForeColor = Color.DimGray;
            LblEstado.Location = new Point(320, 50);
            LblEstado.Name = "LblEstado";
            LblEstado.Size = new Size(150, 20);
            LblEstado.TabIndex = 6;
            LblEstado.Text = "Estado actual";
            // 
            // TxtFechaIngreso
            // 
            TxtFechaIngreso.BackColor = Color.White;
            TxtFechaIngreso.Location = new Point(20, 73);
            TxtFechaIngreso.Name = "TxtFechaIngreso";
            TxtFechaIngreso.ReadOnly = true;
            TxtFechaIngreso.Size = new Size(220, 27);
            TxtFechaIngreso.TabIndex = 5;
            // 
            // LblFechaIngreso
            // 
            LblFechaIngreso.BackColor = Color.Transparent;
            LblFechaIngreso.ForeColor = Color.DimGray;
            LblFechaIngreso.Location = new Point(20, 50);
            LblFechaIngreso.Name = "LblFechaIngreso";
            LblFechaIngreso.Size = new Size(150, 20);
            LblFechaIngreso.TabIndex = 2;
            LblFechaIngreso.Text = "Fecha de ingreso";
            // 
            // LblSolicitud
            // 
            LblSolicitud.BackColor = Color.Transparent;
            LblSolicitud.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSolicitud.ForeColor = Color.DarkGreen;
            LblSolicitud.Location = new Point(20, 10);
            LblSolicitud.Name = "LblSolicitud";
            LblSolicitud.Size = new Size(350, 30);
            LblSolicitud.TabIndex = 1;
            LblSolicitud.Text = "Información de la solicitud";
            // 
            // BtnCerrar
            // 
            BtnCerrar.BackColor = Color.DarkGreen;
            BtnCerrar.Cursor = Cursors.Hand;
            BtnCerrar.FlatStyle = FlatStyle.Flat;
            BtnCerrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCerrar.ForeColor = Color.White;
            BtnCerrar.Location = new Point(665, 610);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(120, 40);
            BtnCerrar.TabIndex = 8;
            BtnCerrar.Text = "Cerrar";
            BtnCerrar.UseVisualStyleBackColor = false;
            // 
            // BtnGuardarEstado
            // 
            BtnGuardarEstado.BackColor = Color.DarkGreen;
            BtnGuardarEstado.Cursor = Cursors.Hand;
            BtnGuardarEstado.FlatStyle = FlatStyle.Flat;
            BtnGuardarEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnGuardarEstado.ForeColor = Color.White;
            BtnGuardarEstado.Location = new Point(515, 610);
            BtnGuardarEstado.Name = "BtnGuardarEstado";
            BtnGuardarEstado.Size = new Size(140, 40);
            BtnGuardarEstado.TabIndex = 9;
            BtnGuardarEstado.Text = "Guardar estado";
            BtnGuardarEstado.UseVisualStyleBackColor = false;
            // 
            // BtnVerAutorizacion
            // 
            BtnVerAutorizacion.BackColor = Color.DarkGreen;
            BtnVerAutorizacion.Cursor = Cursors.Hand;
            BtnVerAutorizacion.FlatStyle = FlatStyle.Flat;
            BtnVerAutorizacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVerAutorizacion.ForeColor = Color.White;
            BtnVerAutorizacion.Location = new Point(345, 610);
            BtnVerAutorizacion.Name = "BtnVerAutorizacion";
            BtnVerAutorizacion.Size = new Size(150, 40);
            BtnVerAutorizacion.TabIndex = 10;
            BtnVerAutorizacion.Text = "Ver autorización";
            BtnVerAutorizacion.UseVisualStyleBackColor = false;
            // 
            // FrmDetalleSolicitud
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(832, 653);
            Controls.Add(BtnVerAutorizacion);
            Controls.Add(BtnGuardarEstado);
            Controls.Add(BtnCerrar);
            Controls.Add(PnlSolicitud);
            Controls.Add(PnlInformacion);
            Controls.Add(PnlDatosPersonales);
            Controls.Add(PnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmDetalleSolicitud";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalle de solicitud - VinkEdu";
            PnlEncabezado.ResumeLayout(false);
            PnlDatosPersonales.ResumeLayout(false);
            PnlDatosPersonales.PerformLayout();
            PnlInformacion.ResumeLayout(false);
            PnlInformacion.PerformLayout();
            PnlSolicitud.ResumeLayout(false);
            PnlSolicitud.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlEncabezado;
        private Label LblTitulo;
        private Panel PnlDatosPersonales;
        private Label LblNombre;
        private Label LblDatosPersonales;
        private Label LblApellido;
        private TextBox TxtNombre;
        private TextBox TxtTelefono;
        private Label LblTelefono;
        private TextBox TxtCI;
        private Label LblCI;
        private TextBox TxtCorreo;
        private Label LblCorreo;
        private Panel PnlInformacion;
        private Label LblInformacion;
        private Label LblUniversidad;
        private TextBox TxtTipo;
        private Label LblTipo;
        private TextBox TxtUniversidad;
        private TextBox TxtNivel;
        private TextBox TxtCarrera;
        private Label LblCarrera;
        private TextBox TxtHabilidades;
        private Panel PnlSolicitud;
        private TextBox TxtFechaIngreso;
        private Label LblFechaIngreso;
        private Label LblSolicitud;
        private Label LblEstado;
        private Button BtnCerrar;
        private ComboBox CmbEstado;
        private Button BtnGuardarEstado;
        private Label LblFechaNacimiento;
        private TextBox TxtApellido;
        private TextBox TxtFechaNacimiento;
        private Button BtnVerAutorizacion;
    }
}