namespace PrestamosBiblioteca
{
    partial class frmPrestamos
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtEstudiante = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCodigo = new TextBox();
            txtTitulo = new TextBox();
            txtDias = new TextBox();
            label5 = new Label();
            dtpPrestamo = new DateTimePicker();
            label6 = new Label();
            dtpDevolucion = new DateTimePicker();
            lblFechaLimite = new Label();
            lblResultado = new Label();
            lblTotalMora = new Label();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 26);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 0;
            label1.Text = "Estudiante";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(113, 23);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(125, 27);
            txtEstudiante.TabIndex = 1;
            txtEstudiante.TextChanged += txtEstudiante_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(273, 26);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 2;
            label2.Text = "Código:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(514, 26);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 3;
            label3.Text = "Título:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 62);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 4;
            label4.Text = "Días:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(340, 23);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 5;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(570, 23);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(125, 27);
            txtTitulo.TabIndex = 6;
            // 
            // txtDias
            // 
            txtDias.Location = new Point(76, 59);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(125, 27);
            txtDias.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(192, 125);
            label5.Name = "label5";
            label5.Size = new Size(142, 20);
            label5.TabIndex = 8;
            label5.Text = "Fecha del préstamo:";
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Location = new Point(340, 120);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new Size(250, 27);
            dtpPrestamo.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(192, 170);
            label6.Name = "label6";
            label6.Size = new Size(148, 20);
            label6.TabIndex = 10;
            label6.Text = "Fecha de devolución:";
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Location = new Point(346, 165);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new Size(250, 27);
            dtpDevolucion.TabIndex = 11;
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Location = new Point(346, 245);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new Size(92, 20);
            lblFechaLimite.TabIndex = 12;
            lblFechaLimite.Text = "Fecha límite:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(238, 291);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(216, 20);
            lblResultado.TabIndex = 13;
            lblResultado.Text = "Retraso: 0 días - Mora: RD$0.00";
            // 
            // lblTotalMora
            // 
            lblTotalMora.AutoSize = true;
            lblTotalMora.Location = new Point(238, 331);
            lblTotalMora.Name = "lblTotalMora";
            lblTotalMora.Size = new Size(183, 20);
            lblTotalMora.TabIndex = 14;
            lblTotalMora.Text = "Mora acumulada: RD$0.00";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(208, 385);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(94, 29);
            btnPrestar.TabIndex = 15;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(327, 385);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(94, 29);
            btnDevolver.TabIndex = 16;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(451, 385);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 453);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(lblTotalMora);
            Controls.Add(lblResultado);
            Controls.Add(lblFechaLimite);
            Controls.Add(dtpDevolucion);
            Controls.Add(label6);
            Controls.Add(dtpPrestamo);
            Controls.Add(label5);
            Controls.Add(txtDias);
            Controls.Add(txtTitulo);
            Controls.Add(txtCodigo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtEstudiante);
            Controls.Add(label1);
            MinimizeBox = false;
            Name = "frmPrestamos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Biblioteca - Préstamos";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEstudiante;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCodigo;
        private TextBox txtTitulo;
        private TextBox txtDias;
        private Label label5;
        private DateTimePicker dtpPrestamo;
        private Label label6;
        private DateTimePicker dtpDevolucion;
        private Label lblFechaLimite;
        private Label lblResultado;
        private Label lblTotalMora;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}
