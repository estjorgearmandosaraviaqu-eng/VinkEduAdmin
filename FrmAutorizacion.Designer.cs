namespace VinkEduAdmin
{
    partial class FrmAutorizacion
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
            BtnCerrar = new Button();
            TxtNombreResponsable = new TextBox();
            TxtCIResponsable = new TextBox();
            TxtParentesco = new TextBox();
            TxtTelefonoResponsable = new TextBox();
            TxtFechaAutorizacion = new TextBox();
            LblNombreResponsable = new Label();
            LblCIResponsable = new Label();
            LblParentesco = new Label();
            LblFechaAutorizacion = new Label();
            LblTelefonoResponsable = new Label();
            SuspendLayout();
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblTitulo.ForeColor = Color.DarkGreen;
            LblTitulo.Location = new Point(25, 20);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(324, 41);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Datos de autorización";
            // 
            // BtnCerrar
            // 
            BtnCerrar.BackColor = Color.DarkGreen;
            BtnCerrar.Cursor = Cursors.Hand;
            BtnCerrar.ForeColor = Color.White;
            BtnCerrar.Location = new Point(475, 310);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(120, 40);
            BtnCerrar.TabIndex = 1;
            BtnCerrar.Text = "Cerrar";
            BtnCerrar.UseVisualStyleBackColor = false;
            // 
            // TxtNombreResponsable
            // 
            TxtNombreResponsable.BackColor = Color.White;
            TxtNombreResponsable.Location = new Point(25, 110);
            TxtNombreResponsable.Name = "TxtNombreResponsable";
            TxtNombreResponsable.ReadOnly = true;
            TxtNombreResponsable.Size = new Size(250, 27);
            TxtNombreResponsable.TabIndex = 2;
       
            // 
            // TxtCIResponsable
            // 
            TxtCIResponsable.BackColor = Color.White;
            TxtCIResponsable.Location = new Point(25, 165);
            TxtCIResponsable.Name = "TxtCIResponsable";
            TxtCIResponsable.ReadOnly = true;
            TxtCIResponsable.Size = new Size(250, 27);
            TxtCIResponsable.TabIndex = 3;
            // 
            // TxtParentesco
            // 
            TxtParentesco.BackColor = Color.White;
            TxtParentesco.Location = new Point(25, 225);
            TxtParentesco.Name = "TxtParentesco";
            TxtParentesco.ReadOnly = true;
            TxtParentesco.Size = new Size(250, 27);
            TxtParentesco.TabIndex = 4;
            // 
            // TxtTelefonoResponsable
            // 
            TxtTelefonoResponsable.BackColor = Color.White;
            TxtTelefonoResponsable.Location = new Point(325, 105);
            TxtTelefonoResponsable.Name = "TxtTelefonoResponsable";
            TxtTelefonoResponsable.ReadOnly = true;
            TxtTelefonoResponsable.Size = new Size(250, 27);
            TxtTelefonoResponsable.TabIndex = 5;
            // 
            // TxtFechaAutorizacion
            // 
            TxtFechaAutorizacion.BackColor = Color.White;
            TxtFechaAutorizacion.Location = new Point(325, 165);
            TxtFechaAutorizacion.Name = "TxtFechaAutorizacion";
            TxtFechaAutorizacion.ReadOnly = true;
            TxtFechaAutorizacion.Size = new Size(250, 27);
            TxtFechaAutorizacion.TabIndex = 6;
            // 
            // LblNombreResponsable
            // 
            LblNombreResponsable.AutoSize = true;
            LblNombreResponsable.BackColor = Color.Transparent;
            LblNombreResponsable.ForeColor = Color.DimGray;
            LblNombreResponsable.Location = new Point(25, 80);
            LblNombreResponsable.Name = "LblNombreResponsable";
            LblNombreResponsable.Size = new Size(173, 20);
            LblNombreResponsable.TabIndex = 7;
            LblNombreResponsable.Text = "Nombre del responsable";
            // 
            // LblCIResponsable
            // 
            LblCIResponsable.AutoSize = true;
            LblCIResponsable.BackColor = Color.Transparent;
            LblCIResponsable.ForeColor = Color.DimGray;
            LblCIResponsable.Location = new Point(25, 140);
            LblCIResponsable.Name = "LblCIResponsable";
            LblCIResponsable.Size = new Size(131, 20);
            LblCIResponsable.TabIndex = 8;
            LblCIResponsable.Text = "CI del responsable";
            // 
            // LblParentesco
            // 
            LblParentesco.AutoSize = true;
            LblParentesco.BackColor = Color.Transparent;
            LblParentesco.ForeColor = Color.DimGray;
            LblParentesco.Location = new Point(25, 200);
            LblParentesco.Name = "LblParentesco";
            LblParentesco.Size = new Size(80, 20);
            LblParentesco.TabIndex = 9;
            LblParentesco.Text = "Parentesco";
            // 
            // LblFechaAutorizacion
            // 
            LblFechaAutorizacion.AutoSize = true;
            LblFechaAutorizacion.BackColor = Color.Transparent;
            LblFechaAutorizacion.ForeColor = Color.DimGray;
            LblFechaAutorizacion.Location = new Point(325, 140);
            LblFechaAutorizacion.Name = "LblFechaAutorizacion";
            LblFechaAutorizacion.Size = new Size(154, 20);
            LblFechaAutorizacion.TabIndex = 10;
            LblFechaAutorizacion.Text = "Fecha de autorización";
            // 
            // LblTelefonoResponsable
            // 
            LblTelefonoResponsable.AutoSize = true;
            LblTelefonoResponsable.BackColor = Color.Transparent;
            LblTelefonoResponsable.ForeColor = Color.DimGray;
            LblTelefonoResponsable.Location = new Point(325, 80);
            LblTelefonoResponsable.Name = "LblTelefonoResponsable";
            LblTelefonoResponsable.Size = new Size(176, 20);
            LblTelefonoResponsable.TabIndex = 11;
            LblTelefonoResponsable.Text = "Teléfono del responsable";
            // 
            // FrmAutorizacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(632, 353);
            Controls.Add(LblTelefonoResponsable);
            Controls.Add(LblFechaAutorizacion);
            Controls.Add(LblParentesco);
            Controls.Add(LblCIResponsable);
            Controls.Add(LblNombreResponsable);
            Controls.Add(TxtFechaAutorizacion);
            Controls.Add(TxtTelefonoResponsable);
            Controls.Add(TxtParentesco);
            Controls.Add(TxtCIResponsable);
            Controls.Add(TxtNombreResponsable);
            Controls.Add(BtnCerrar);
            Controls.Add(LblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAutorizacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Autorización del responsable";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblTitulo;
        private Button BtnCerrar;
        private TextBox TxtNombreResponsable;
        private TextBox TxtCIResponsable;
        private TextBox TxtParentesco;
        private TextBox TxtTelefonoResponsable;
        private TextBox TxtFechaAutorizacion;
        private Label LblNombreResponsable;
        private Label LblCIResponsable;
        private Label LblParentesco;
        private Label LblFechaAutorizacion;
        private Label LblTelefonoResponsable;
    }
}