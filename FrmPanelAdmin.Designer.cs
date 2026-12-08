namespace VinkEduAdmin
{
    partial class FrmPanelAdmin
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint1 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint2 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            PnlMenu = new Panel();
            BtnCerrarSesion = new Button();
            BtnSeguimiento = new Button();
            BtnTareas = new Button();
            BtnParticipantes = new Button();
            BtnSolicitudes = new Button();
            BtnInicio = new Button();
            LblSubtitulo = new Label();
            LblTitulo = new Label();
            PnlContenido = new Panel();
            PnlRegistrosRecientes = new Panel();
            DgvRegistrosRecientes = new DataGridView();
            LblTituloRecientes = new Label();
            PnlGraficoParticipantes = new Panel();
            ChartParticipantes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblTituloGrafico = new Label();
            PnlTareasCompletadas = new Panel();
            LblNumeroTareasCompletadas = new Label();
            LblTituloTareasCompletadas = new Label();
            PnlTareasPendientes = new Panel();
            LblNumeroTareasPendientes = new Label();
            LblTituloTareasPendientes = new Label();
            PnlSolicitudes = new Panel();
            LblNumeroSolicitudes = new Label();
            LblTituloSolicitudes = new Label();
            PnlTotalActivos = new Panel();
            LblNumeroActivos = new Label();
            LblTituloActivos = new Label();
            LblDescripcionInicio = new Label();
            LblBienvenida = new Label();
            PnlModulo = new Panel();
            PnlMenu.SuspendLayout();
            PnlContenido.SuspendLayout();
            PnlRegistrosRecientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvRegistrosRecientes).BeginInit();
            PnlGraficoParticipantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ChartParticipantes).BeginInit();
            PnlTareasCompletadas.SuspendLayout();
            PnlTareasPendientes.SuspendLayout();
            PnlSolicitudes.SuspendLayout();
            PnlTotalActivos.SuspendLayout();
            SuspendLayout();
            // 
            // PnlMenu
            // 
            PnlMenu.BackColor = Color.DarkGreen;
            PnlMenu.Controls.Add(BtnCerrarSesion);
            PnlMenu.Controls.Add(BtnSeguimiento);
            PnlMenu.Controls.Add(BtnTareas);
            PnlMenu.Controls.Add(BtnParticipantes);
            PnlMenu.Controls.Add(BtnSolicitudes);
            PnlMenu.Controls.Add(BtnInicio);
            PnlMenu.Controls.Add(LblSubtitulo);
            PnlMenu.Controls.Add(LblTitulo);
            PnlMenu.Dock = DockStyle.Left;
            PnlMenu.Location = new Point(0, 0);
            PnlMenu.Name = "PnlMenu";
            PnlMenu.Size = new Size(250, 677);
            PnlMenu.TabIndex = 0;
            PnlMenu.Paint += PnlMenu_Paint;
            // 
            // BtnCerrarSesion
            // 
            BtnCerrarSesion.BackColor = Color.DimGray;
            BtnCerrarSesion.Cursor = Cursors.Hand;
            BtnCerrarSesion.FlatAppearance.BorderSize = 0;
            BtnCerrarSesion.FlatStyle = FlatStyle.Flat;
            BtnCerrarSesion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnCerrarSesion.ForeColor = Color.White;
            BtnCerrarSesion.Location = new Point(15, 620);
            BtnCerrarSesion.Name = "BtnCerrarSesion";
            BtnCerrarSesion.Size = new Size(220, 45);
            BtnCerrarSesion.TabIndex = 7;
            BtnCerrarSesion.Text = "Cerrar sesión";
            BtnCerrarSesion.UseVisualStyleBackColor = false;
            BtnCerrarSesion.Click += BtnCerrarSesion_Click;
            // 
            // BtnSeguimiento
            // 
            BtnSeguimiento.BackColor = Color.DarkGreen;
            BtnSeguimiento.Cursor = Cursors.Hand;
            BtnSeguimiento.FlatAppearance.BorderSize = 0;
            BtnSeguimiento.FlatStyle = FlatStyle.Flat;
            BtnSeguimiento.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnSeguimiento.ForeColor = Color.White;
            BtnSeguimiento.Location = new Point(15, 380);
            BtnSeguimiento.Name = "BtnSeguimiento";
            BtnSeguimiento.Size = new Size(220, 45);
            BtnSeguimiento.TabIndex = 6;
            BtnSeguimiento.Text = "Seguimiento";
            BtnSeguimiento.TextAlign = ContentAlignment.MiddleLeft;
            BtnSeguimiento.UseVisualStyleBackColor = false;
            BtnSeguimiento.Click += BtnSeguimiento_Click;
            // 
            // BtnTareas
            // 
            BtnTareas.BackColor = Color.DarkGreen;
            BtnTareas.Cursor = Cursors.Hand;
            BtnTareas.FlatAppearance.BorderSize = 0;
            BtnTareas.FlatStyle = FlatStyle.Flat;
            BtnTareas.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnTareas.ForeColor = Color.White;
            BtnTareas.Location = new Point(15, 320);
            BtnTareas.Name = "BtnTareas";
            BtnTareas.Size = new Size(220, 45);
            BtnTareas.TabIndex = 5;
            BtnTareas.Text = "Áreas";
            BtnTareas.TextAlign = ContentAlignment.MiddleLeft;
            BtnTareas.UseVisualStyleBackColor = false;
            BtnTareas.Click += BtnTareas_Click;
            // 
            // BtnParticipantes
            // 
            BtnParticipantes.BackColor = Color.DarkGreen;
            BtnParticipantes.Cursor = Cursors.Hand;
            BtnParticipantes.FlatAppearance.BorderSize = 0;
            BtnParticipantes.FlatStyle = FlatStyle.Flat;
            BtnParticipantes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnParticipantes.ForeColor = Color.White;
            BtnParticipantes.Location = new Point(15, 260);
            BtnParticipantes.Name = "BtnParticipantes";
            BtnParticipantes.Size = new Size(220, 45);
            BtnParticipantes.TabIndex = 4;
            BtnParticipantes.Text = "Participantes";
            BtnParticipantes.TextAlign = ContentAlignment.MiddleLeft;
            BtnParticipantes.UseVisualStyleBackColor = false;
            BtnParticipantes.Click += BtnParticipantes_Click;
            // 
            // BtnSolicitudes
            // 
            BtnSolicitudes.BackColor = Color.DarkGreen;
            BtnSolicitudes.Cursor = Cursors.Hand;
            BtnSolicitudes.FlatAppearance.BorderSize = 0;
            BtnSolicitudes.FlatStyle = FlatStyle.Flat;
            BtnSolicitudes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnSolicitudes.ForeColor = Color.White;
            BtnSolicitudes.Location = new Point(15, 200);
            BtnSolicitudes.Name = "BtnSolicitudes";
            BtnSolicitudes.Size = new Size(220, 45);
            BtnSolicitudes.TabIndex = 3;
            BtnSolicitudes.Text = "Solicitudes";
            BtnSolicitudes.TextAlign = ContentAlignment.MiddleLeft;
            BtnSolicitudes.UseVisualStyleBackColor = false;
            BtnSolicitudes.Click += BtnSolicitudes_Click;
            // 
            // BtnInicio
            // 
            BtnInicio.BackColor = Color.DarkGreen;
            BtnInicio.Cursor = Cursors.Hand;
            BtnInicio.FlatAppearance.BorderSize = 0;
            BtnInicio.FlatStyle = FlatStyle.Flat;
            BtnInicio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnInicio.ForeColor = Color.White;
            BtnInicio.Location = new Point(15, 140);
            BtnInicio.Name = "BtnInicio";
            BtnInicio.Size = new Size(220, 45);
            BtnInicio.TabIndex = 2;
            BtnInicio.Text = "Inicio";
            BtnInicio.TextAlign = ContentAlignment.MiddleLeft;
            BtnInicio.UseVisualStyleBackColor = false;
            BtnInicio.Click += BtnInicio_Click_1;
            // 
            // LblSubtitulo
            // 
            LblSubtitulo.BackColor = Color.Transparent;
            LblSubtitulo.ForeColor = Color.Honeydew;
            LblSubtitulo.Location = new Point(25, 75);
            LblSubtitulo.Name = "LblSubtitulo";
            LblSubtitulo.Size = new Size(200, 25);
            LblSubtitulo.TabIndex = 1;
            LblSubtitulo.Text = "Panel administrativo";
            LblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblTitulo
            // 
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.White;
            LblTitulo.Location = new Point(25, 30);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(200, 45);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "VinkEdu";
            LblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PnlContenido
            // 
            PnlContenido.BorderStyle = BorderStyle.FixedSingle;
            PnlContenido.Controls.Add(PnlRegistrosRecientes);
            PnlContenido.Controls.Add(PnlGraficoParticipantes);
            PnlContenido.Controls.Add(PnlTareasCompletadas);
            PnlContenido.Controls.Add(PnlTareasPendientes);
            PnlContenido.Controls.Add(PnlSolicitudes);
            PnlContenido.Controls.Add(PnlTotalActivos);
            PnlContenido.Controls.Add(LblDescripcionInicio);
            PnlContenido.Controls.Add(LblBienvenida);
            PnlContenido.Controls.Add(PnlModulo);
            PnlContenido.Dock = DockStyle.Fill;
            PnlContenido.Location = new Point(250, 0);
            PnlContenido.Name = "PnlContenido";
            PnlContenido.Size = new Size(1056, 677);
            PnlContenido.TabIndex = 1;
            PnlContenido.Paint += PnlContenido_Paint;
            // 
            // PnlRegistrosRecientes
            // 
            PnlRegistrosRecientes.BorderStyle = BorderStyle.FixedSingle;
            PnlRegistrosRecientes.Controls.Add(DgvRegistrosRecientes);
            PnlRegistrosRecientes.Controls.Add(LblTituloRecientes);
            PnlRegistrosRecientes.Location = new Point(455, 270);
            PnlRegistrosRecientes.Name = "PnlRegistrosRecientes";
            PnlRegistrosRecientes.Size = new Size(570, 300);
            PnlRegistrosRecientes.TabIndex = 7;
            // 
            // DgvRegistrosRecientes
            // 
            DgvRegistrosRecientes.AllowUserToAddRows = false;
            DgvRegistrosRecientes.AllowUserToDeleteRows = false;
            DgvRegistrosRecientes.AllowUserToResizeRows = false;
            DgvRegistrosRecientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvRegistrosRecientes.BackgroundColor = Color.White;
            DgvRegistrosRecientes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MintCream;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.DarkGreen;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvRegistrosRecientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvRegistrosRecientes.ColumnHeadersHeight = 35;
            DgvRegistrosRecientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DgvRegistrosRecientes.EnableHeadersVisualStyles = false;
            DgvRegistrosRecientes.GridColor = Color.Gainsboro;
            DgvRegistrosRecientes.Location = new Point(15, 50);
            DgvRegistrosRecientes.MultiSelect = false;
            DgvRegistrosRecientes.Name = "DgvRegistrosRecientes";
            DgvRegistrosRecientes.ReadOnly = true;
            DgvRegistrosRecientes.RowHeadersVisible = false;
            DgvRegistrosRecientes.RowHeadersWidth = 51;
            DgvRegistrosRecientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvRegistrosRecientes.Size = new Size(540, 230);
            DgvRegistrosRecientes.TabIndex = 1;
            // 
            // LblTituloRecientes
            // 
            LblTituloRecientes.BackColor = Color.Transparent;
            LblTituloRecientes.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTituloRecientes.ForeColor = Color.DarkGreen;
            LblTituloRecientes.Location = new Point(15, 10);
            LblTituloRecientes.Name = "LblTituloRecientes";
            LblTituloRecientes.Size = new Size(530, 30);
            LblTituloRecientes.TabIndex = 0;
            LblTituloRecientes.Text = "Registros recientes";
            // 
            // PnlGraficoParticipantes
            // 
            PnlGraficoParticipantes.BorderStyle = BorderStyle.FixedSingle;
            PnlGraficoParticipantes.Controls.Add(ChartParticipantes);
            PnlGraficoParticipantes.Controls.Add(LblTituloGrafico);
            PnlGraficoParticipantes.Location = new Point(35, 270);
            PnlGraficoParticipantes.Name = "PnlGraficoParticipantes";
            PnlGraficoParticipantes.Size = new Size(400, 300);
            PnlGraficoParticipantes.TabIndex = 6;
            PnlGraficoParticipantes.Paint += PnlGraficoParticipantes_Paint;
            // 
            // ChartParticipantes
            // 
            ChartParticipantes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            ChartParticipantes.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            ChartParticipantes.Legends.Add(legend1);
            ChartParticipantes.Location = new Point(15, 50);
            ChartParticipantes.Name = "ChartParticipantes";
            ChartParticipantes.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Color = Color.DarkGreen;
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            dataPoint1.Color = Color.DarkGreen;
            dataPoint2.Color = Color.DimGray;
            series1.Points.Add(dataPoint1);
            series1.Points.Add(dataPoint2);
            ChartParticipantes.Series.Add(series1);
            ChartParticipantes.Size = new Size(370, 230);
            ChartParticipantes.TabIndex = 1;
            ChartParticipantes.Text = "chart1";
            // 
            // LblTituloGrafico
            // 
            LblTituloGrafico.BackColor = Color.Transparent;
            LblTituloGrafico.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTituloGrafico.ForeColor = Color.DarkGreen;
            LblTituloGrafico.Location = new Point(15, 10);
            LblTituloGrafico.Name = "LblTituloGrafico";
            LblTituloGrafico.Size = new Size(370, 30);
            LblTituloGrafico.TabIndex = 0;
            LblTituloGrafico.Text = "Participantes activos por tipo";
            // 
            // PnlTareasCompletadas
            // 
            PnlTareasCompletadas.BackColor = Color.Honeydew;
            PnlTareasCompletadas.BorderStyle = BorderStyle.FixedSingle;
            PnlTareasCompletadas.Controls.Add(LblNumeroTareasCompletadas);
            PnlTareasCompletadas.Controls.Add(LblTituloTareasCompletadas);
            PnlTareasCompletadas.Location = new Point(695, 125);
            PnlTareasCompletadas.Name = "PnlTareasCompletadas";
            PnlTareasCompletadas.Size = new Size(200, 115);
            PnlTareasCompletadas.TabIndex = 5;
            // 
            // LblNumeroTareasCompletadas
            // 
            LblNumeroTareasCompletadas.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNumeroTareasCompletadas.ForeColor = Color.DarkGreen;
            LblNumeroTareasCompletadas.Location = new Point(15, 45);
            LblNumeroTareasCompletadas.Name = "LblNumeroTareasCompletadas";
            LblNumeroTareasCompletadas.Size = new Size(170, 45);
            LblNumeroTareasCompletadas.TabIndex = 1;
            LblNumeroTareasCompletadas.Text = "0";
            // 
            // LblTituloTareasCompletadas
            // 
            LblTituloTareasCompletadas.ForeColor = Color.DimGray;
            LblTituloTareasCompletadas.Location = new Point(15, 15);
            LblTituloTareasCompletadas.Name = "LblTituloTareasCompletadas";
            LblTituloTareasCompletadas.Size = new Size(170, 25);
            LblTituloTareasCompletadas.TabIndex = 0;
            LblTituloTareasCompletadas.Text = "Tareas completadas";
            // 
            // PnlTareasPendientes
            // 
            PnlTareasPendientes.BackColor = Color.Honeydew;
            PnlTareasPendientes.BorderStyle = BorderStyle.FixedSingle;
            PnlTareasPendientes.Controls.Add(LblNumeroTareasPendientes);
            PnlTareasPendientes.Controls.Add(LblTituloTareasPendientes);
            PnlTareasPendientes.Location = new Point(475, 125);
            PnlTareasPendientes.Name = "PnlTareasPendientes";
            PnlTareasPendientes.Size = new Size(200, 115);
            PnlTareasPendientes.TabIndex = 4;
            // 
            // LblNumeroTareasPendientes
            // 
            LblNumeroTareasPendientes.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNumeroTareasPendientes.ForeColor = Color.DarkGreen;
            LblNumeroTareasPendientes.Location = new Point(15, 45);
            LblNumeroTareasPendientes.Name = "LblNumeroTareasPendientes";
            LblNumeroTareasPendientes.Size = new Size(170, 45);
            LblNumeroTareasPendientes.TabIndex = 1;
            LblNumeroTareasPendientes.Text = "0";
            // 
            // LblTituloTareasPendientes
            // 
            LblTituloTareasPendientes.ForeColor = Color.DimGray;
            LblTituloTareasPendientes.Location = new Point(15, 15);
            LblTituloTareasPendientes.Name = "LblTituloTareasPendientes";
            LblTituloTareasPendientes.Size = new Size(170, 25);
            LblTituloTareasPendientes.TabIndex = 0;
            LblTituloTareasPendientes.Text = "Tareas pendientes";
            // 
            // PnlSolicitudes
            // 
            PnlSolicitudes.BackColor = Color.Honeydew;
            PnlSolicitudes.BorderStyle = BorderStyle.FixedSingle;
            PnlSolicitudes.Controls.Add(LblNumeroSolicitudes);
            PnlSolicitudes.Controls.Add(LblTituloSolicitudes);
            PnlSolicitudes.Location = new Point(255, 125);
            PnlSolicitudes.Name = "PnlSolicitudes";
            PnlSolicitudes.Size = new Size(200, 118);
            PnlSolicitudes.TabIndex = 3;
            // 
            // LblNumeroSolicitudes
            // 
            LblNumeroSolicitudes.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNumeroSolicitudes.ForeColor = Color.DarkGreen;
            LblNumeroSolicitudes.Location = new Point(15, 45);
            LblNumeroSolicitudes.Name = "LblNumeroSolicitudes";
            LblNumeroSolicitudes.Size = new Size(170, 45);
            LblNumeroSolicitudes.TabIndex = 1;
            LblNumeroSolicitudes.Text = "0";
            // 
            // LblTituloSolicitudes
            // 
            LblTituloSolicitudes.ForeColor = Color.DimGray;
            LblTituloSolicitudes.Location = new Point(15, 15);
            LblTituloSolicitudes.Name = "LblTituloSolicitudes";
            LblTituloSolicitudes.Size = new Size(170, 25);
            LblTituloSolicitudes.TabIndex = 0;
            LblTituloSolicitudes.Text = "Solicitudes pendientes";
            // 
            // PnlTotalActivos
            // 
            PnlTotalActivos.BackColor = Color.Honeydew;
            PnlTotalActivos.BorderStyle = BorderStyle.FixedSingle;
            PnlTotalActivos.Controls.Add(LblNumeroActivos);
            PnlTotalActivos.Controls.Add(LblTituloActivos);
            PnlTotalActivos.Location = new Point(35, 125);
            PnlTotalActivos.Name = "PnlTotalActivos";
            PnlTotalActivos.Size = new Size(200, 115);
            PnlTotalActivos.TabIndex = 2;
            // 
            // LblNumeroActivos
            // 
            LblNumeroActivos.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNumeroActivos.ForeColor = Color.DarkGreen;
            LblNumeroActivos.Location = new Point(15, 45);
            LblNumeroActivos.Name = "LblNumeroActivos";
            LblNumeroActivos.Size = new Size(170, 45);
            LblNumeroActivos.TabIndex = 1;
            LblNumeroActivos.Text = "0";
            // 
            // LblTituloActivos
            // 
            LblTituloActivos.ForeColor = Color.DimGray;
            LblTituloActivos.Location = new Point(15, 15);
            LblTituloActivos.Name = "LblTituloActivos";
            LblTituloActivos.Size = new Size(170, 25);
            LblTituloActivos.TabIndex = 0;
            LblTituloActivos.Text = "Participantes activos";
            // 
            // LblDescripcionInicio
            // 
            LblDescripcionInicio.BackColor = Color.Transparent;
            LblDescripcionInicio.Font = new Font("Segoe UI", 10F);
            LblDescripcionInicio.ForeColor = Color.DimGray;
            LblDescripcionInicio.Location = new Point(35, 70);
            LblDescripcionInicio.Name = "LblDescripcionInicio";
            LblDescripcionInicio.Size = new Size(600, 25);
            LblDescripcionInicio.TabIndex = 1;
            LblDescripcionInicio.Text = "Resumen general de la fundación";
            LblDescripcionInicio.Click += LblDescripcionInicio_Click;
            // 
            // LblBienvenida
            // 
            LblBienvenida.BackColor = Color.Transparent;
            LblBienvenida.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblBienvenida.ForeColor = Color.DarkGreen;
            LblBienvenida.Location = new Point(35, 25);
            LblBienvenida.Name = "LblBienvenida";
            LblBienvenida.Size = new Size(600, 40);
            LblBienvenida.TabIndex = 0;
            LblBienvenida.Text = "Bienvenido a VinkEdu";
            // 
            // PnlModulo
            // 
            PnlModulo.Dock = DockStyle.Fill;
            PnlModulo.Location = new Point(0, 0);
            PnlModulo.Name = "PnlModulo";
            PnlModulo.Size = new Size(1054, 675);
            PnlModulo.TabIndex = 8;
            PnlModulo.Visible = false;
            // 
            // FrmPanelAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1306, 677);
            Controls.Add(PnlContenido);
            Controls.Add(PnlMenu);
            MinimumSize = new Size(1100, 650);
            Name = "FrmPanelAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VinkEdu - Panel administrativo";
            WindowState = FormWindowState.Maximized;
            PnlMenu.ResumeLayout(false);
            PnlContenido.ResumeLayout(false);
            PnlRegistrosRecientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvRegistrosRecientes).EndInit();
            PnlGraficoParticipantes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ChartParticipantes).EndInit();
            PnlTareasCompletadas.ResumeLayout(false);
            PnlTareasPendientes.ResumeLayout(false);
            PnlSolicitudes.ResumeLayout(false);
            PnlTotalActivos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlMenu;
        private Label LblTitulo;
        private Panel PnlContenido;
        private Button BtnSeguimiento;
        private Button BtnTareas;
        private Button BtnParticipantes;
        private Button BtnSolicitudes;
        private Button BtnInicio;
        private Label LblSubtitulo;
        private Button BtnCerrarSesion;
        private Label LblDescripcionInicio;
        private Label LblBienvenida;
        private Panel PnlTareasCompletadas;
        private Panel PnlTareasPendientes;
        private Panel PnlSolicitudes;
        private Panel PnlTotalActivos;
        private Label LblNumeroTareasCompletadas;
        private Label LblTituloTareasCompletadas;
        private Label LblNumeroTareasPendientes;
        private Label LblTituloTareasPendientes;
        private Label LblNumeroSolicitudes;
        private Label LblTituloSolicitudes;
        private Label LblNumeroActivos;
        private Label LblTituloActivos;
        private Panel PnlRegistrosRecientes;
        private Panel PnlGraficoParticipantes;
        private Label LblTituloGrafico;
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartParticipantes;
        private Label LblTituloRecientes;
        private DataGridView DgvRegistrosRecientes;
        private Panel PnlModulo;
    }
}