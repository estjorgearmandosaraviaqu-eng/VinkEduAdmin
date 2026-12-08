namespace VinkEduAdmin
{
    partial class FrmSeguimiento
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
            LblTitulo = new Label();
            LblDescripcion = new Label();
            PnlSeleccion = new Panel();
            LblSeleccionar = new Label();
            CmbParticipante = new ComboBox();
            LblTipoParticipante = new Label();
            PnlRegistro = new Panel();
            LblTituloRegistro = new Label();
            LblFecha = new Label();
            DtpFecha = new DateTimePicker();
            LblResponsable = new Label();
            TxtResponsable = new TextBox();
            LblDesempeno = new Label();
            CmbDesempeno = new ComboBox();
            LblParticipacion = new Label();
            CmbParticipacion = new ComboBox();
            LblAvances = new Label();
            TxtAvances = new TextBox();
            LblObservaciones = new Label();
            TxtObservaciones = new TextBox();
            BtnGuardar = new Button();
            BtnLimpiar = new Button();
            LblHistorial = new Label();
            DgvSeguimientos = new DataGridView();
            PnlSeleccion.SuspendLayout();
            PnlRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvSeguimientos).BeginInit();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.ForestGreen;
            LblTitulo.Location = new Point(30, 25);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(534, 50);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Seguimiento de participantes";
            // 
            // LblDescripcion
            // 
            LblDescripcion.AutoSize = true;
            LblDescripcion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDescripcion.ForeColor = Color.DimGray;
            LblDescripcion.Location = new Point(32, 68);
            LblDescripcion.Name = "LblDescripcion";
            LblDescripcion.Size = new Size(370, 23);
            LblDescripcion.TabIndex = 1;
            LblDescripcion.Text = "Control de avances, desempeño y participación";
            // 
            // PnlSeleccion
            // 
            PnlSeleccion.BackColor = Color.Honeydew;
            PnlSeleccion.BorderStyle = BorderStyle.FixedSingle;
            PnlSeleccion.Controls.Add(LblTipoParticipante);
            PnlSeleccion.Controls.Add(CmbParticipante);
            PnlSeleccion.Controls.Add(LblSeleccionar);
            PnlSeleccion.Location = new Point(30, 115);
            PnlSeleccion.Name = "PnlSeleccion";
            PnlSeleccion.Padding = new Padding(10, 10, 10, 10);
            PnlSeleccion.Size = new Size(910, 100);
            PnlSeleccion.TabIndex = 2;
            // 
            // LblSeleccionar
            // 
            LblSeleccionar.AutoSize = true;
            LblSeleccionar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSeleccionar.ForeColor = Color.ForestGreen;
            LblSeleccionar.Location = new Point(10, 10);
            LblSeleccionar.Name = "LblSeleccionar";
            LblSeleccionar.Size = new Size(203, 23);
            LblSeleccionar.TabIndex = 0;
            LblSeleccionar.Text = "Seleccionar participante";
            // 
            // CmbParticipante
            // 
            CmbParticipante.BackColor = Color.White;
            CmbParticipante.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbParticipante.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbParticipante.FormattingEnabled = true;
            CmbParticipante.Location = new Point(10, 45);
            CmbParticipante.Name = "CmbParticipante";
            CmbParticipante.Size = new Size(500, 31);
            CmbParticipante.TabIndex = 1;
            // 
            // LblTipoParticipante
            // 
            LblTipoParticipante.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblTipoParticipante.ForeColor = Color.DimGray;
            LblTipoParticipante.Location = new Point(540, 48);
            LblTipoParticipante.Name = "LblTipoParticipante";
            LblTipoParticipante.Size = new Size(300, 25);
            LblTipoParticipante.TabIndex = 3;
            LblTipoParticipante.Text = "Tipo: -";
            // 
            // PnlRegistro
            // 
            PnlRegistro.BackColor = Color.White;
            PnlRegistro.BorderStyle = BorderStyle.FixedSingle;
            PnlRegistro.Controls.Add(TxtObservaciones);
            PnlRegistro.Controls.Add(LblObservaciones);
            PnlRegistro.Controls.Add(TxtAvances);
            PnlRegistro.Controls.Add(LblAvances);
            PnlRegistro.Controls.Add(CmbParticipacion);
            PnlRegistro.Controls.Add(LblParticipacion);
            PnlRegistro.Controls.Add(CmbDesempeno);
            PnlRegistro.Controls.Add(LblDesempeno);
            PnlRegistro.Controls.Add(TxtResponsable);
            PnlRegistro.Controls.Add(LblResponsable);
            PnlRegistro.Controls.Add(DtpFecha);
            PnlRegistro.Controls.Add(LblFecha);
            PnlRegistro.Controls.Add(LblTituloRegistro);
            PnlRegistro.Location = new Point(30, 235);
            PnlRegistro.Name = "PnlRegistro";
            PnlRegistro.Padding = new Padding(10, 10, 10, 10);
            PnlRegistro.Size = new Size(910, 245);
            PnlRegistro.TabIndex = 3;
            // 
            // LblTituloRegistro
            // 
            LblTituloRegistro.AutoSize = true;
            LblTituloRegistro.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTituloRegistro.ForeColor = Color.ForestGreen;
            LblTituloRegistro.Location = new Point(10, 10);
            LblTituloRegistro.Name = "LblTituloRegistro";
            LblTituloRegistro.Size = new Size(250, 31);
            LblTituloRegistro.TabIndex = 0;
            LblTituloRegistro.Text = "Registrar seguimiento";
            // 
            // LblFecha
            // 
            LblFecha.AutoSize = true;
            LblFecha.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblFecha.ForeColor = Color.DimGray;
            LblFecha.Location = new Point(10, 55);
            LblFecha.Name = "LblFecha";
            LblFecha.Size = new Size(184, 23);
            LblFecha.TabIndex = 1;
            LblFecha.Text = "Fecha de seguimiento";
            // 
            // DtpFecha
            // 
            DtpFecha.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DtpFecha.Format = DateTimePickerFormat.Short;
            DtpFecha.Location = new Point(10, 82);
            DtpFecha.Name = "DtpFecha";
            DtpFecha.Size = new Size(180, 27);
            DtpFecha.TabIndex = 2;
            // 
            // LblResponsable
            // 
            LblResponsable.AutoSize = true;
            LblResponsable.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblResponsable.ForeColor = Color.DimGray;
            LblResponsable.Location = new Point(220, 55);
            LblResponsable.Name = "LblResponsable";
            LblResponsable.Size = new Size(109, 23);
            LblResponsable.TabIndex = 3;
            LblResponsable.Text = "Responsable";
            // 
            // TxtResponsable
            // 
            TxtResponsable.BackColor = Color.White;
            TxtResponsable.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtResponsable.ForeColor = Color.DimGray;
            TxtResponsable.Location = new Point(220, 82);
            TxtResponsable.MaxLength = 80;
            TxtResponsable.Name = "TxtResponsable";
            TxtResponsable.Size = new Size(250, 30);
            TxtResponsable.TabIndex = 4;
            // 
            // LblDesempeno
            // 
            LblDesempeno.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblDesempeno.ForeColor = Color.DimGray;
            LblDesempeno.Location = new Point(500, 55);
            LblDesempeno.Name = "LblDesempeno";
            LblDesempeno.Size = new Size(180, 25);
            LblDesempeno.TabIndex = 5;
            LblDesempeno.Text = "Desempeño";
            // 
            // CmbDesempeno
            // 
            CmbDesempeno.BackColor = Color.White;
            CmbDesempeno.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbDesempeno.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbDesempeno.ForeColor = Color.DimGray;
            CmbDesempeno.FormattingEnabled = true;
            CmbDesempeno.Location = new Point(500, 82);
            CmbDesempeno.Name = "CmbDesempeno";
            CmbDesempeno.Size = new Size(180, 31);
            CmbDesempeno.TabIndex = 6;
            // 
            // LblParticipacion
            // 
            LblParticipacion.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblParticipacion.Location = new Point(700, 55);
            LblParticipacion.Name = "LblParticipacion";
            LblParticipacion.Size = new Size(180, 25);
            LblParticipacion.TabIndex = 7;
            LblParticipacion.Text = "Participación";
            // 
            // CmbParticipacion
            // 
            CmbParticipacion.BackColor = Color.White;
            CmbParticipacion.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbParticipacion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbParticipacion.ForeColor = Color.DimGray;
            CmbParticipacion.FormattingEnabled = true;
            CmbParticipacion.Location = new Point(700, 82);
            CmbParticipacion.Name = "CmbParticipacion";
            CmbParticipacion.Size = new Size(180, 31);
            CmbParticipacion.TabIndex = 8;
            // 
            // LblAvances
            // 
            LblAvances.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAvances.Location = new Point(10, 125);
            LblAvances.Name = "LblAvances";
            LblAvances.Size = new Size(250, 25);
            LblAvances.TabIndex = 9;
            LblAvances.Text = "Avances registrados";
            // 
            // TxtAvances
            // 
            TxtAvances.BackColor = Color.White;
            TxtAvances.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtAvances.ForeColor = Color.DimGray;
            TxtAvances.Location = new Point(10, 152);
            TxtAvances.MaxLength = 500;
            TxtAvances.Multiline = true;
            TxtAvances.Name = "TxtAvances";
            TxtAvances.ScrollBars = ScrollBars.Vertical;
            TxtAvances.Size = new Size(420, 65);
            TxtAvances.TabIndex = 10;
            // 
            // LblObservaciones
            // 
            LblObservaciones.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblObservaciones.Location = new Point(460, 125);
            LblObservaciones.Name = "LblObservaciones";
            LblObservaciones.Size = new Size(250, 25);
            LblObservaciones.TabIndex = 11;
            LblObservaciones.Text = "Observaciones";
            // 
            // TxtObservaciones
            // 
            TxtObservaciones.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtObservaciones.ForeColor = Color.DimGray;
            TxtObservaciones.Location = new Point(460, 152);
            TxtObservaciones.MaxLength = 500;
            TxtObservaciones.Multiline = true;
            TxtObservaciones.Name = "TxtObservaciones";
            TxtObservaciones.ScrollBars = ScrollBars.Vertical;
            TxtObservaciones.Size = new Size(420, 65);
            TxtObservaciones.TabIndex = 12;
            // 
            // BtnGuardar
            // 
            BtnGuardar.BackColor = Color.ForestGreen;
            BtnGuardar.Cursor = Cursors.Hand;
            BtnGuardar.FlatAppearance.BorderSize = 0;
            BtnGuardar.FlatStyle = FlatStyle.Flat;
            BtnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnGuardar.ForeColor = Color.White;
            BtnGuardar.Location = new Point(650, 495);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(180, 40);
            BtnGuardar.TabIndex = 4;
            BtnGuardar.Text = "Guardar seguimiento";
            BtnGuardar.UseVisualStyleBackColor = false;
            // 
            // BtnLimpiar
            // 
            BtnLimpiar.BackColor = Color.Gainsboro;
            BtnLimpiar.Cursor = Cursors.Hand;
            BtnLimpiar.FlatAppearance.BorderSize = 0;
            BtnLimpiar.FlatStyle = FlatStyle.Flat;
            BtnLimpiar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLimpiar.Location = new Point(840, 495);
            BtnLimpiar.Name = "BtnLimpiar";
            BtnLimpiar.Size = new Size(100, 40);
            BtnLimpiar.TabIndex = 5;
            BtnLimpiar.Text = "Limpiar";
            BtnLimpiar.UseVisualStyleBackColor = false;
            // 
            // LblHistorial
            // 
            LblHistorial.AutoSize = true;
            LblHistorial.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblHistorial.ForeColor = Color.ForestGreen;
            LblHistorial.Location = new Point(30, 555);
            LblHistorial.Name = "LblHistorial";
            LblHistorial.Size = new Size(314, 35);
            LblHistorial.TabIndex = 6;
            LblHistorial.Text = "Historial de seguimientos";
            // 
            // DgvSeguimientos
            // 
            DgvSeguimientos.AllowUserToAddRows = false;
            DgvSeguimientos.AllowUserToDeleteRows = false;
            DgvSeguimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvSeguimientos.BackgroundColor = Color.White;
            DgvSeguimientos.BorderStyle = BorderStyle.None;
            DgvSeguimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSeguimientos.Location = new Point(30, 590);
            DgvSeguimientos.MultiSelect = false;
            DgvSeguimientos.Name = "DgvSeguimientos";
            DgvSeguimientos.ReadOnly = true;
            DgvSeguimientos.RowHeadersVisible = false;
            DgvSeguimientos.RowHeadersWidth = 51;
            DgvSeguimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvSeguimientos.Size = new Size(910, 250);
            DgvSeguimientos.TabIndex = 7;
            // 
            // FrmSeguimiento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(982, 603);
            Controls.Add(DgvSeguimientos);
            Controls.Add(LblHistorial);
            Controls.Add(BtnLimpiar);
            Controls.Add(BtnGuardar);
            Controls.Add(PnlRegistro);
            Controls.Add(PnlSeleccion);
            Controls.Add(LblDescripcion);
            Controls.Add(LblTitulo);
            ForeColor = Color.DimGray;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmSeguimiento";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmSeguimiento";
            PnlSeleccion.ResumeLayout(false);
            PnlSeleccion.PerformLayout();
            PnlRegistro.ResumeLayout(false);
            PnlRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvSeguimientos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Label LblDescripcion;
        private Panel PnlSeleccion;
        private ComboBox CmbParticipante;
        private Label LblSeleccionar;
        private Label LblTipoParticipante;
        private Panel PnlRegistro;
        private Label LblTituloRegistro;
        private TextBox TxtResponsable;
        private Label LblResponsable;
        private DateTimePicker DtpFecha;
        private Label LblFecha;
        private Label LblParticipacion;
        private ComboBox CmbDesempeno;
        private Label LblDesempeno;
        private TextBox TxtAvances;
        private Label LblAvances;
        private ComboBox CmbParticipacion;
        private TextBox TxtObservaciones;
        private Label LblObservaciones;
        private Button BtnGuardar;
        private Button BtnLimpiar;
        private Label LblHistorial;
        private DataGridView DgvSeguimientos;
    }
}