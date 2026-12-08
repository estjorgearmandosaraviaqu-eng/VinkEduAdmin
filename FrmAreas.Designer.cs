namespace VinkEduAdmin
{
    partial class FrmAreas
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
            PnlEducacion = new FlowLayoutPanel();
            PnlViolencia = new FlowLayoutPanel();
            PnlAmbiente = new FlowLayoutPanel();
            PnlEmprendimiento = new FlowLayoutPanel();
            PnlLegal = new FlowLayoutPanel();
            LblEducacion = new Label();
            LblViolencia = new Label();
            LblAmbiente = new Label();
            LblEmprendimiento = new Label();
            LblLegal = new Label();
            LblCantEducacion = new Label();
            LblCantViolencia = new Label();
            LblCantAmbiente = new Label();
            LblCantEmprendimiento = new Label();
            LblCantLegal = new Label();
            LblTituloParticipantes = new Label();
            CmbAreas = new ComboBox();
            BtnActualizar = new Button();
            DgvAreas = new DataGridView();
            PnlEducacion.SuspendLayout();
            PnlViolencia.SuspendLayout();
            PnlAmbiente.SuspendLayout();
            PnlEmprendimiento.SuspendLayout();
            PnlLegal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvAreas).BeginInit();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.ForestGreen;
            LblTitulo.Location = new Point(30, 25);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(308, 50);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Áreas de trabajo";
            // 
            // LblDescripcion
            // 
            LblDescripcion.AutoSize = true;
            LblDescripcion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDescripcion.ForeColor = Color.DimGray;
            LblDescripcion.Location = new Point(32, 68);
            LblDescripcion.Name = "LblDescripcion";
            LblDescripcion.Size = new Size(343, 23);
            LblDescripcion.TabIndex = 1;
            LblDescripcion.Text = "Consulta de áreas y participantes asignados";
            // 
            // PnlEducacion
            // 
            PnlEducacion.BackColor = Color.Honeydew;
            PnlEducacion.Controls.Add(LblEducacion);
            PnlEducacion.Controls.Add(LblCantEducacion);
            PnlEducacion.Location = new Point(30, 115);
            PnlEducacion.Name = "PnlEducacion";
            PnlEducacion.Padding = new Padding(10);
            PnlEducacion.Size = new Size(290, 125);
            PnlEducacion.TabIndex = 2;
            // 
            // PnlViolencia
            // 
            PnlViolencia.BackColor = Color.Honeydew;
            PnlViolencia.Controls.Add(LblViolencia);
            PnlViolencia.Controls.Add(LblCantViolencia);
            PnlViolencia.Location = new Point(340, 115);
            PnlViolencia.Name = "PnlViolencia";
            PnlViolencia.Padding = new Padding(10);
            PnlViolencia.Size = new Size(290, 125);
            PnlViolencia.TabIndex = 3;
            // 
            // PnlAmbiente
            // 
            PnlAmbiente.BackColor = Color.Honeydew;
            PnlAmbiente.Controls.Add(LblAmbiente);
            PnlAmbiente.Controls.Add(LblCantAmbiente);
            PnlAmbiente.Location = new Point(650, 115);
            PnlAmbiente.Name = "PnlAmbiente";
            PnlAmbiente.Padding = new Padding(10);
            PnlAmbiente.Size = new Size(290, 125);
            PnlAmbiente.TabIndex = 4;
            // 
            // PnlEmprendimiento
            // 
            PnlEmprendimiento.BackColor = Color.Honeydew;
            PnlEmprendimiento.Controls.Add(LblEmprendimiento);
            PnlEmprendimiento.Controls.Add(LblCantEmprendimiento);
            PnlEmprendimiento.Location = new Point(185, 260);
            PnlEmprendimiento.Name = "PnlEmprendimiento";
            PnlEmprendimiento.Padding = new Padding(10);
            PnlEmprendimiento.Size = new Size(290, 125);
            PnlEmprendimiento.TabIndex = 5;
            // 
            // PnlLegal
            // 
            PnlLegal.BackColor = Color.Honeydew;
            PnlLegal.Controls.Add(LblLegal);
            PnlLegal.Controls.Add(LblCantLegal);
            PnlLegal.Location = new Point(495, 260);
            PnlLegal.Name = "PnlLegal";
            PnlLegal.Padding = new Padding(10);
            PnlLegal.Size = new Size(290, 125);
            PnlLegal.TabIndex = 6;
            // 
            // LblEducacion
            // 
            LblEducacion.BackColor = Color.Transparent;
            LblEducacion.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEducacion.ForeColor = Color.ForestGreen;
            LblEducacion.Location = new Point(10, 10);
            LblEducacion.Margin = new Padding(0);
            LblEducacion.Name = "LblEducacion";
            LblEducacion.Size = new Size(260, 45);
            LblEducacion.TabIndex = 0;
            LblEducacion.Text = "Educación integral inclusiva";
            LblEducacion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblViolencia
            // 
            LblViolencia.BackColor = Color.Transparent;
            LblViolencia.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblViolencia.ForeColor = Color.ForestGreen;
            LblViolencia.Location = new Point(10, 10);
            LblViolencia.Margin = new Padding(0);
            LblViolencia.Name = "LblViolencia";
            LblViolencia.Size = new Size(260, 45);
            LblViolencia.TabIndex = 7;
            LblViolencia.Text = "Prevención de toda Forma de Violencia";
            LblViolencia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblAmbiente
            // 
            LblAmbiente.BackColor = Color.Transparent;
            LblAmbiente.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAmbiente.ForeColor = Color.ForestGreen;
            LblAmbiente.Location = new Point(10, 10);
            LblAmbiente.Margin = new Padding(0);
            LblAmbiente.Name = "LblAmbiente";
            LblAmbiente.Size = new Size(260, 45);
            LblAmbiente.TabIndex = 8;
            LblAmbiente.Text = "Cuidado del medio ambiente y protección de animales";
            LblAmbiente.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblEmprendimiento
            // 
            LblEmprendimiento.BackColor = Color.Transparent;
            LblEmprendimiento.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblEmprendimiento.ForeColor = Color.ForestGreen;
            LblEmprendimiento.Location = new Point(10, 10);
            LblEmprendimiento.Margin = new Padding(0);
            LblEmprendimiento.Name = "LblEmprendimiento";
            LblEmprendimiento.Size = new Size(260, 45);
            LblEmprendimiento.TabIndex = 9;
            LblEmprendimiento.Text = "Apoyo al emprendimiento";
            LblEmprendimiento.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // LblLegal
            // 
            LblLegal.BackColor = Color.Transparent;
            LblLegal.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblLegal.ForeColor = Color.ForestGreen;
            LblLegal.Location = new Point(10, 10);
            LblLegal.Margin = new Padding(0);
            LblLegal.Name = "LblLegal";
            LblLegal.Size = new Size(260, 45);
            LblLegal.TabIndex = 10;
            LblLegal.Text = "Asesoría Legal";
            LblLegal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblCantEducacion
            // 
            LblCantEducacion.BackColor = Color.Transparent;
            LblCantEducacion.ForeColor = Color.DimGray;
            LblCantEducacion.Location = new Point(13, 55);
            LblCantEducacion.Name = "LblCantEducacion";
            LblCantEducacion.Size = new Size(250, 25);
            LblCantEducacion.TabIndex = 1;
            LblCantEducacion.Text = "0 participantes";
            LblCantEducacion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblCantViolencia
            // 
            LblCantViolencia.BackColor = Color.Transparent;
            LblCantViolencia.ForeColor = Color.DimGray;
            LblCantViolencia.Location = new Point(13, 55);
            LblCantViolencia.Name = "LblCantViolencia";
            LblCantViolencia.Size = new Size(250, 25);
            LblCantViolencia.TabIndex = 8;
            LblCantViolencia.Text = "0 participantes";
            LblCantViolencia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblCantAmbiente
            // 
            LblCantAmbiente.BackColor = Color.Transparent;
            LblCantAmbiente.ForeColor = Color.DimGray;
            LblCantAmbiente.Location = new Point(13, 55);
            LblCantAmbiente.Name = "LblCantAmbiente";
            LblCantAmbiente.Size = new Size(250, 25);
            LblCantAmbiente.TabIndex = 9;
            LblCantAmbiente.Text = "0 participantes";
            LblCantAmbiente.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblCantEmprendimiento
            // 
            LblCantEmprendimiento.BackColor = Color.Transparent;
            LblCantEmprendimiento.ForeColor = Color.DimGray;
            LblCantEmprendimiento.Location = new Point(13, 55);
            LblCantEmprendimiento.Name = "LblCantEmprendimiento";
            LblCantEmprendimiento.Size = new Size(250, 25);
            LblCantEmprendimiento.TabIndex = 10;
            LblCantEmprendimiento.Text = "0 participantes";
            LblCantEmprendimiento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblCantLegal
            // 
            LblCantLegal.BackColor = Color.Transparent;
            LblCantLegal.ForeColor = Color.DimGray;
            LblCantLegal.Location = new Point(13, 55);
            LblCantLegal.Name = "LblCantLegal";
            LblCantLegal.Size = new Size(250, 25);
            LblCantLegal.TabIndex = 11;
            LblCantLegal.Text = "0 participantes";
            LblCantLegal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblTituloParticipantes
            // 
            LblTituloParticipantes.BackColor = Color.Transparent;
            LblTituloParticipantes.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTituloParticipantes.ForeColor = Color.ForestGreen;
            LblTituloParticipantes.Location = new Point(30, 410);
            LblTituloParticipantes.Name = "LblTituloParticipantes";
            LblTituloParticipantes.Size = new Size(500, 35);
            LblTituloParticipantes.TabIndex = 7;
            LblTituloParticipantes.Text = "Participantes por área";
            // 
            // CmbAreas
            // 
            CmbAreas.BackColor = Color.White;
            CmbAreas.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbAreas.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CmbAreas.ForeColor = Color.DimGray;
            CmbAreas.FormattingEnabled = true;
            CmbAreas.Location = new Point(30, 455);
            CmbAreas.Name = "CmbAreas";
            CmbAreas.Size = new Size(400, 31);
            CmbAreas.TabIndex = 8;
            // 
            // BtnActualizar
            // 
            BtnActualizar.BackColor = Color.ForestGreen;
            BtnActualizar.Cursor = Cursors.Hand;
            BtnActualizar.FlatAppearance.BorderSize = 0;
            BtnActualizar.FlatStyle = FlatStyle.Flat;
            BtnActualizar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnActualizar.ForeColor = Color.White;
            BtnActualizar.Location = new Point(790, 455);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(150, 35);
            BtnActualizar.TabIndex = 9;
            BtnActualizar.Text = "Actualizar";
            BtnActualizar.UseVisualStyleBackColor = false;
            // 
            // DgvAreas
            // 
            DgvAreas.AllowUserToAddRows = false;
            DgvAreas.AllowUserToDeleteRows = false;
            DgvAreas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvAreas.BackgroundColor = Color.White;
            DgvAreas.BorderStyle = BorderStyle.None;
            DgvAreas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvAreas.Location = new Point(30, 510);
            DgvAreas.MultiSelect = false;
            DgvAreas.Name = "DgvAreas";
            DgvAreas.ReadOnly = true;
            DgvAreas.RowHeadersVisible = false;
            DgvAreas.RowHeadersWidth = 51;
            DgvAreas.ScrollBars = ScrollBars.None;
            DgvAreas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvAreas.Size = new Size(910, 120);
            DgvAreas.TabIndex = 10;
            // 
            // FrmAreas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(982, 603);
            Controls.Add(DgvAreas);
            Controls.Add(BtnActualizar);
            Controls.Add(CmbAreas);
            Controls.Add(LblTituloParticipantes);
            Controls.Add(PnlLegal);
            Controls.Add(PnlEmprendimiento);
            Controls.Add(PnlAmbiente);
            Controls.Add(PnlViolencia);
            Controls.Add(PnlEducacion);
            Controls.Add(LblDescripcion);
            Controls.Add(LblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmAreas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAreas";
            PnlEducacion.ResumeLayout(false);
            PnlViolencia.ResumeLayout(false);
            PnlAmbiente.ResumeLayout(false);
            PnlEmprendimiento.ResumeLayout(false);
            PnlLegal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvAreas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Label LblDescripcion;
        private FlowLayoutPanel PnlEducacion;
        private FlowLayoutPanel PnlViolencia;
        private FlowLayoutPanel PnlAmbiente;
        private FlowLayoutPanel PnlEmprendimiento;
        private FlowLayoutPanel PnlLegal;
        private Label LblEducacion;
        private Label LblViolencia;
        private Label LblAmbiente;
        private Label LblEmprendimiento;
        private Label LblLegal;
        private Label LblCantEducacion;
        private Label LblCantViolencia;
        private Label LblCantAmbiente;
        private Label LblCantEmprendimiento;
        private Label LblCantLegal;
        private Label LblTituloParticipantes;
        private ComboBox CmbAreas;
        private Button BtnActualizar;
        private DataGridView DgvAreas;
    }
}