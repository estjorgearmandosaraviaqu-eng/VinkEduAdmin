namespace VinkEduAdmin
{
    partial class FrmParticipantes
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            LblTitulo = new Label();
            LblDescripcion = new Label();
            PnlTotal = new Panel();
            LblTotalActivos = new Label();
            LblCantidadActivos = new Label();
            PnlVoluntarios = new Panel();
            LblCantidadVoluntarios = new Label();
            LblVoluntarios = new Label();
            PnlPasantes = new Panel();
            LblCantidadPasantes = new Label();
            LblPasantes = new Label();
            TxtBuscar = new TextBox();
            BtnActualizar = new Button();
            DgvParticipantes = new DataGridView();
            PnlTotal.SuspendLayout();
            PnlVoluntarios.SuspendLayout();
            PnlPasantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvParticipantes).BeginInit();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.ForestGreen;
            LblTitulo.Location = new Point(30, 25);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(249, 50);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Participantes";
            // 
            // LblDescripcion
            // 
            LblDescripcion.BackColor = Color.Transparent;
            LblDescripcion.Font = new Font("Segoe UI", 10F);
            LblDescripcion.ForeColor = Color.DimGray;
            LblDescripcion.Location = new Point(32, 68);
            LblDescripcion.Name = "LblDescripcion";
            LblDescripcion.Size = new Size(600, 25);
            LblDescripcion.TabIndex = 1;
            LblDescripcion.Text = "Administración de voluntarios y pasantes aceptados";
            // 
            // PnlTotal
            // 
            PnlTotal.BackColor = Color.Honeydew;
            PnlTotal.Controls.Add(LblCantidadActivos);
            PnlTotal.Controls.Add(LblTotalActivos);
            PnlTotal.Location = new Point(30, 115);
            PnlTotal.Name = "PnlTotal";
            PnlTotal.Size = new Size(290, 105);
            PnlTotal.TabIndex = 2;
            // 
            // LblTotalActivos
            // 
            LblTotalActivos.AutoSize = true;
            LblTotalActivos.BackColor = Color.Transparent;
            LblTotalActivos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTotalActivos.ForeColor = Color.ForestGreen;
            LblTotalActivos.Location = new Point(15, 15);
            LblTotalActivos.Name = "LblTotalActivos";
            LblTotalActivos.Size = new Size(213, 23);
            LblTotalActivos.TabIndex = 0;
            LblTotalActivos.Text = "PARTICIPANTES ACTIVOS";
            // 
            // LblCantidadActivos
            // 
            LblCantidadActivos.BackColor = Color.Transparent;
            LblCantidadActivos.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCantidadActivos.ForeColor = Color.DarkGreen;
            LblCantidadActivos.Location = new Point(15, 43);
            LblCantidadActivos.Name = "LblCantidadActivos";
            LblCantidadActivos.Size = new Size(250, 45);
            LblCantidadActivos.TabIndex = 1;
            LblCantidadActivos.Text = "0";
            // 
            // PnlVoluntarios
            // 
            PnlVoluntarios.BackColor = Color.Honeydew;
            PnlVoluntarios.Controls.Add(LblCantidadVoluntarios);
            PnlVoluntarios.Controls.Add(LblVoluntarios);
            PnlVoluntarios.Location = new Point(340, 115);
            PnlVoluntarios.Name = "PnlVoluntarios";
            PnlVoluntarios.Size = new Size(290, 105);
            PnlVoluntarios.TabIndex = 3;
            // 
            // LblCantidadVoluntarios
            // 
            LblCantidadVoluntarios.BackColor = Color.Transparent;
            LblCantidadVoluntarios.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCantidadVoluntarios.ForeColor = Color.DarkGreen;
            LblCantidadVoluntarios.Location = new Point(15, 43);
            LblCantidadVoluntarios.Name = "LblCantidadVoluntarios";
            LblCantidadVoluntarios.Size = new Size(250, 45);
            LblCantidadVoluntarios.TabIndex = 1;
            LblCantidadVoluntarios.Text = "0";
            // 
            // LblVoluntarios
            // 
            LblVoluntarios.AutoSize = true;
            LblVoluntarios.BackColor = Color.Transparent;
            LblVoluntarios.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblVoluntarios.ForeColor = Color.ForestGreen;
            LblVoluntarios.Location = new Point(15, 15);
            LblVoluntarios.Name = "LblVoluntarios";
            LblVoluntarios.Size = new Size(128, 23);
            LblVoluntarios.TabIndex = 0;
            LblVoluntarios.Text = "VOLUNTARIOS";
            // 
            // PnlPasantes
            // 
            PnlPasantes.BackColor = Color.Honeydew;
            PnlPasantes.Controls.Add(LblCantidadPasantes);
            PnlPasantes.Controls.Add(LblPasantes);
            PnlPasantes.Location = new Point(650, 115);
            PnlPasantes.Name = "PnlPasantes";
            PnlPasantes.Size = new Size(290, 105);
            PnlPasantes.TabIndex = 4;
            // 
            // LblCantidadPasantes
            // 
            LblCantidadPasantes.BackColor = Color.Transparent;
            LblCantidadPasantes.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCantidadPasantes.ForeColor = Color.DarkGreen;
            LblCantidadPasantes.Location = new Point(15, 43);
            LblCantidadPasantes.Name = "LblCantidadPasantes";
            LblCantidadPasantes.Size = new Size(250, 45);
            LblCantidadPasantes.TabIndex = 1;
            LblCantidadPasantes.Text = "0";
            // 
            // LblPasantes
            // 
            LblPasantes.AutoSize = true;
            LblPasantes.BackColor = Color.Transparent;
            LblPasantes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblPasantes.ForeColor = Color.ForestGreen;
            LblPasantes.Location = new Point(15, 15);
            LblPasantes.Name = "LblPasantes";
            LblPasantes.Size = new Size(95, 23);
            LblPasantes.TabIndex = 0;
            LblPasantes.Text = "PASANTES";
            // 
            // TxtBuscar
            // 
            TxtBuscar.BorderStyle = BorderStyle.FixedSingle;
            TxtBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBuscar.ForeColor = Color.DimGray;
            TxtBuscar.Location = new Point(30, 250);
            TxtBuscar.Name = "TxtBuscar";
            TxtBuscar.Size = new Size(400, 30);
            TxtBuscar.TabIndex = 5;
            // 
            // BtnActualizar
            // 
            BtnActualizar.BackColor = Color.ForestGreen;
            BtnActualizar.Cursor = Cursors.Hand;
            BtnActualizar.FlatAppearance.BorderSize = 0;
            BtnActualizar.FlatStyle = FlatStyle.Flat;
            BtnActualizar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnActualizar.ForeColor = Color.White;
            BtnActualizar.Location = new Point(790, 250);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(150, 35);
            BtnActualizar.TabIndex = 6;
            BtnActualizar.Text = "Actualizar";
            BtnActualizar.UseVisualStyleBackColor = false;
            // 
            // DgvParticipantes
            // 
            DgvParticipantes.AllowUserToAddRows = false;
            DgvParticipantes.AllowUserToDeleteRows = false;
            DgvParticipantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvParticipantes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DgvParticipantes.BackgroundColor = Color.White;
            DgvParticipantes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.ForestGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ButtonShadow;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DgvParticipantes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DgvParticipantes.ColumnHeadersHeight = 40;
            DgvParticipantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Honeydew;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.DarkGreen;
            dataGridViewCellStyle2.Padding = new Padding(0);
            dataGridViewCellStyle2.SelectionBackColor = Color.DimGray;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DgvParticipantes.DefaultCellStyle = dataGridViewCellStyle2;
            DgvParticipantes.EnableHeadersVisualStyles = false;
            DgvParticipantes.Location = new Point(30, 305);
            DgvParticipantes.MultiSelect = false;
            DgvParticipantes.Name = "DgvParticipantes";
            DgvParticipantes.ReadOnly = true;
            DgvParticipantes.RowHeadersVisible = false;
            DgvParticipantes.RowHeadersWidth = 51;
            DgvParticipantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvParticipantes.Size = new Size(910, 310);
            DgvParticipantes.TabIndex = 7;
            // 
            // FrmParticipantes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(982, 603);
            Controls.Add(DgvParticipantes);
            Controls.Add(BtnActualizar);
            Controls.Add(TxtBuscar);
            Controls.Add(PnlPasantes);
            Controls.Add(PnlVoluntarios);
            Controls.Add(PnlTotal);
            Controls.Add(LblDescripcion);
            Controls.Add(LblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmParticipantes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Participantes";
            PnlTotal.ResumeLayout(false);
            PnlTotal.PerformLayout();
            PnlVoluntarios.ResumeLayout(false);
            PnlVoluntarios.PerformLayout();
            PnlPasantes.ResumeLayout(false);
            PnlPasantes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DgvParticipantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Label LblDescripcion;
        private Panel PnlTotal;
        private Label LblCantidadActivos;
        private Label LblTotalActivos;
        private Panel PnlVoluntarios;
        private Label LblCantidadVoluntarios;
        private Label LblVoluntarios;
        private Panel PnlPasantes;
        private Label LblCantidadPasantes;
        private Label LblPasantes;
        private TextBox TxtBuscar;
        private Button BtnActualizar;
        private DataGridView DgvParticipantes;
    }
}