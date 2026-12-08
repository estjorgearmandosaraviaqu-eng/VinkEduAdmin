namespace VinkEduAdmin
{
    partial class FrmSolicitudes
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            LblTitulo = new Label();
            LblDescripcion = new Label();
            TxtBuscar = new TextBox();
            BtnBuscar = new Button();
            DgvSolicitudes = new DataGridView();
            BtnVerDetalle = new Button();
            BtnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)DgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.BackColor = Color.Transparent;
            LblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.DarkGreen;
            LblTitulo.Location = new Point(35, 25);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(212, 50);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Solicitudes";
            // 
            // LblDescripcion
            // 
            LblDescripcion.BackColor = Color.Transparent;
            LblDescripcion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblDescripcion.ForeColor = Color.DimGray;
            LblDescripcion.Location = new Point(38, 75);
            LblDescripcion.Name = "LblDescripcion";
            LblDescripcion.Size = new Size(650, 30);
            LblDescripcion.TabIndex = 1;
            LblDescripcion.Text = "Administración de solicitudes de voluntarios y pasantes";
            // 
            // TxtBuscar
            // 
            TxtBuscar.BackColor = Color.WhiteSmoke;
            TxtBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBuscar.ForeColor = Color.Black;
            TxtBuscar.Location = new Point(38, 135);
            TxtBuscar.Name = "TxtBuscar";
            TxtBuscar.Size = new Size(300, 30);
            TxtBuscar.TabIndex = 2;
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackColor = Color.DarkGreen;
            BtnBuscar.Cursor = Cursors.Hand;
            BtnBuscar.FlatAppearance.BorderSize = 0;
            BtnBuscar.FlatStyle = FlatStyle.Flat;
            BtnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnBuscar.ForeColor = Color.White;
            BtnBuscar.Location = new Point(350, 133);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(110, 38);
            BtnBuscar.TabIndex = 3;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = false;
            // 
            // DgvSolicitudes
            // 
            DgvSolicitudes.AllowUserToAddRows = false;
            DgvSolicitudes.AllowUserToResizeColumns = false;
            DgvSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvSolicitudes.BackgroundColor = Color.White;
            DgvSolicitudes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.DarkGreen;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DgvSolicitudes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.Padding = new Padding(5, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.DarkSeaGreen;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            DgvSolicitudes.DefaultCellStyle = dataGridViewCellStyle4;
            DgvSolicitudes.EnableHeadersVisualStyles = false;
            DgvSolicitudes.Location = new Point(38, 194);
            DgvSolicitudes.MultiSelect = false;
            DgvSolicitudes.Name = "DgvSolicitudes";
            DgvSolicitudes.ReadOnly = true;
            DgvSolicitudes.RowHeadersVisible = false;
            DgvSolicitudes.RowHeadersWidth = 51;
            DgvSolicitudes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvSolicitudes.Size = new Size(1100, 420);
            DgvSolicitudes.TabIndex = 4;
            // 
            // BtnVerDetalle
            // 
            BtnVerDetalle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnVerDetalle.BackColor = Color.DarkGreen;
            BtnVerDetalle.Cursor = Cursors.Hand;
            BtnVerDetalle.FlatAppearance.BorderSize = 0;
            BtnVerDetalle.FlatStyle = FlatStyle.Flat;
            BtnVerDetalle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnVerDetalle.ForeColor = Color.White;
            BtnVerDetalle.Location = new Point(38, 645);
            BtnVerDetalle.Name = "BtnVerDetalle";
            BtnVerDetalle.Size = new Size(140, 42);
            BtnVerDetalle.TabIndex = 5;
            BtnVerDetalle.Text = "Ver detalles";
            BtnVerDetalle.UseVisualStyleBackColor = false;
            // 
            // BtnActualizar
            // 
            BtnActualizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnActualizar.BackColor = Color.ForestGreen;
            BtnActualizar.Cursor = Cursors.Hand;
            BtnActualizar.FlatAppearance.BorderSize = 0;
            BtnActualizar.FlatStyle = FlatStyle.Flat;
            BtnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnActualizar.ForeColor = Color.White;
            BtnActualizar.Location = new Point(195, 645);
            BtnActualizar.Name = "BtnActualizar";
            BtnActualizar.Size = new Size(140, 42);
            BtnActualizar.TabIndex = 6;
            BtnActualizar.Text = "Actualizar";
            BtnActualizar.UseVisualStyleBackColor = false;
            // 
            // FrmSolicitudes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(BtnActualizar);
            Controls.Add(BtnVerDetalle);
            Controls.Add(DgvSolicitudes);
            Controls.Add(BtnBuscar);
            Controls.Add(TxtBuscar);
            Controls.Add(LblDescripcion);
            Controls.Add(LblTitulo);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmSolicitudes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de solicitudes - VinkEdu";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)DgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Label LblDescripcion;
        private TextBox TxtBuscar;
        private Button BtnBuscar;
        private DataGridView DgvSolicitudes;
        private Button BtnVerDetalle;
        private Button BtnActualizar;
    }
}