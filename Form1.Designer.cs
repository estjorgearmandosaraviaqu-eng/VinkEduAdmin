namespace VinkEduAdmin
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PnlLateral = new Panel();
            LblVinkEdu = new Label();
            LblFundacion = new Label();
            PnlLogin = new Panel();
            LblPie = new Label();
            BtnIniciarSesion = new Button();
            TxtContrasena = new TextBox();
            LblContrasena = new Label();
            TxtUsuario = new TextBox();
            LblUsuario = new Label();
            LblSubtitulo = new Label();
            LblBienvenido = new Label();
            PnlLateral.SuspendLayout();
            PnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // PnlLateral
            // 
            PnlLateral.BackColor = Color.ForestGreen;
            PnlLateral.Controls.Add(LblVinkEdu);
            PnlLateral.Controls.Add(LblFundacion);
            PnlLateral.Location = new Point(0, 0);
            PnlLateral.Name = "PnlLateral";
            PnlLateral.Size = new Size(380, 561);
            PnlLateral.TabIndex = 0;
            // 
            // LblVinkEdu
            // 
            LblVinkEdu.AutoSize = true;
            LblVinkEdu.BackColor = Color.Transparent;
            LblVinkEdu.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblVinkEdu.ForeColor = Color.White;
            LblVinkEdu.Location = new Point(65, 170);
            LblVinkEdu.Name = "LblVinkEdu";
            LblVinkEdu.Size = new Size(207, 62);
            LblVinkEdu.TabIndex = 0;
            LblVinkEdu.Text = "VinkEdu";
            LblVinkEdu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblFundacion
            // 
            LblFundacion.AutoSize = true;
            LblFundacion.BackColor = Color.Transparent;
            LblFundacion.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblFundacion.ForeColor = Color.Honeydew;
            LblFundacion.Location = new Point(65, 230);
            LblFundacion.Name = "LblFundacion";
            LblFundacion.Size = new Size(242, 23);
            LblFundacion.TabIndex = 1;
            LblFundacion.Text = "Fundación Educar para la Vida";
            LblFundacion.TextAlign = ContentAlignment.MiddleCenter;
            LblFundacion.Click += label1_Click;
            // 
            // PnlLogin
            // 
            PnlLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PnlLogin.BackColor = Color.White;
            PnlLogin.Controls.Add(LblPie);
            PnlLogin.Controls.Add(BtnIniciarSesion);
            PnlLogin.Controls.Add(TxtContrasena);
            PnlLogin.Controls.Add(LblContrasena);
            PnlLogin.Controls.Add(TxtUsuario);
            PnlLogin.Controls.Add(LblUsuario);
            PnlLogin.Controls.Add(LblSubtitulo);
            PnlLogin.Controls.Add(LblBienvenido);
            PnlLogin.Location = new Point(380, 0);
            PnlLogin.Name = "PnlLogin";
            PnlLogin.Size = new Size(604, 561);
            PnlLogin.TabIndex = 1;
            // 
            // LblPie
            // 
            LblPie.AutoSize = true;
            LblPie.BackColor = Color.Transparent;
            LblPie.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblPie.ForeColor = Color.DimGray;
            LblPie.Location = new Point(148, 433);
            LblPie.Name = "LblPie";
            LblPie.Size = new Size(276, 17);
            LblPie.TabIndex = 7;
            LblPie.Text = "VinkEdu - Sistema de gestión de participantes";
            LblPie.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnIniciarSesion
            // 
            BtnIniciarSesion.BackColor = Color.ForestGreen;
            BtnIniciarSesion.Cursor = Cursors.Hand;
            BtnIniciarSesion.FlatStyle = FlatStyle.Flat;
            BtnIniciarSesion.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnIniciarSesion.ForeColor = Color.White;
            BtnIniciarSesion.Location = new Point(90, 385);
            BtnIniciarSesion.Name = "BtnIniciarSesion";
            BtnIniciarSesion.Size = new Size(400, 45);
            BtnIniciarSesion.TabIndex = 6;
            BtnIniciarSesion.Text = "Iniciar sesión";
            BtnIniciarSesion.UseVisualStyleBackColor = false;
            BtnIniciarSesion.Click += BtnAcceder_Click;
            // 
            // TxtContrasena
            // 
            TxtContrasena.BackColor = Color.WhiteSmoke;
            TxtContrasena.BorderStyle = BorderStyle.FixedSingle;
            TxtContrasena.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtContrasena.ForeColor = Color.Black;
            TxtContrasena.Location = new Point(90, 315);
            TxtContrasena.Name = "TxtContrasena";
            TxtContrasena.PasswordChar = '$';
            TxtContrasena.Size = new Size(400, 31);
            TxtContrasena.TabIndex = 5;
            TxtContrasena.UseSystemPasswordChar = true;
            // 
            // LblContrasena
            // 
            LblContrasena.AutoSize = true;
            LblContrasena.BackColor = Color.Transparent;
            LblContrasena.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblContrasena.ForeColor = Color.DarkGreen;
            LblContrasena.ImageAlign = ContentAlignment.MiddleLeft;
            LblContrasena.Location = new Point(90, 285);
            LblContrasena.Name = "LblContrasena";
            LblContrasena.Size = new Size(99, 23);
            LblContrasena.TabIndex = 4;
            LblContrasena.Text = "Contraseña";
            // 
            // TxtUsuario
            // 
            TxtUsuario.BackColor = Color.WhiteSmoke;
            TxtUsuario.BorderStyle = BorderStyle.FixedSingle;
            TxtUsuario.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtUsuario.ForeColor = Color.Black;
            TxtUsuario.Location = new Point(90, 225);
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.Size = new Size(400, 31);
            TxtUsuario.TabIndex = 3;
            // 
            // LblUsuario
            // 
            LblUsuario.AutoSize = true;
            LblUsuario.BackColor = Color.Transparent;
            LblUsuario.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblUsuario.ForeColor = Color.DarkGreen;
            LblUsuario.Location = new Point(90, 195);
            LblUsuario.Name = "LblUsuario";
            LblUsuario.Size = new Size(70, 23);
            LblUsuario.TabIndex = 2;
            LblUsuario.Text = "Usuario";
            LblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblSubtitulo
            // 
            LblSubtitulo.AutoSize = true;
            LblSubtitulo.BackColor = Color.Transparent;
            LblSubtitulo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblSubtitulo.ForeColor = Color.DimGray;
            LblSubtitulo.Location = new Point(90, 130);
            LblSubtitulo.Name = "LblSubtitulo";
            LblSubtitulo.Size = new Size(309, 23);
            LblSubtitulo.TabIndex = 1;
            LblSubtitulo.Text = "Ingresa tus credenciales para continuar";
            LblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            LblSubtitulo.Click += label1_Click_1;
            // 
            // LblBienvenido
            // 
            LblBienvenido.AutoSize = true;
            LblBienvenido.BackColor = Color.Transparent;
            LblBienvenido.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblBienvenido.ForeColor = Color.DarkGreen;
            LblBienvenido.Location = new Point(90, 75);
            LblBienvenido.Name = "LblBienvenido";
            LblBienvenido.Size = new Size(234, 54);
            LblBienvenido.TabIndex = 0;
            LblBienvenido.Text = "Bienvenido";
            LblBienvenido.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(982, 553);
            Controls.Add(PnlLogin);
            Controls.Add(PnlLateral);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VinkEdu - Acceso";
            Load += Form1_Load;
            PnlLateral.ResumeLayout(false);
            PnlLateral.PerformLayout();
            PnlLogin.ResumeLayout(false);
            PnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel PnlLateral;
        private Panel PnlLogin;
        private Label LblFundacion;
        private Label LblVinkEdu;
        private Label LblBienvenido;
        private Label LblSubtitulo;
        private Label LblUsuario;
        private Label LblContrasena;
        private TextBox TxtUsuario;
        private Button BtnIniciarSesion;
        private TextBox TxtContrasena;
        private Label LblPie;
    }
}
