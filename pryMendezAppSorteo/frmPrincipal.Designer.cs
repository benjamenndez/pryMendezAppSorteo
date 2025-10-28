namespace pryMendezAppSorteo
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblNombreSorteo = new Label();
            txtNombre = new TextBox();
            dtmFecha = new DateTimePicker();
            lblFechaSorteo = new Label();
            txtCantidadParticipantes = new TextBox();
            lblCantidadParticipantes = new Label();
            btnRegistrar = new Button();
            SuspendLayout();
            // 
            // lblNombreSorteo
            // 
            lblNombreSorteo.AutoSize = true;
            lblNombreSorteo.Location = new Point(52, 20);
            lblNombreSorteo.Name = "lblNombreSorteo";
            lblNombreSorteo.Size = new Size(106, 15);
            lblNombreSorteo.TabIndex = 0;
            lblNombreSorteo.Text = "Nombre del sorteo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(164, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(143, 23);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // dtmFecha
            // 
            dtmFecha.Format = DateTimePickerFormat.Short;
            dtmFecha.Location = new Point(164, 56);
            dtmFecha.Name = "dtmFecha";
            dtmFecha.Size = new Size(101, 23);
            dtmFecha.TabIndex = 2;
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.Location = new Point(65, 62);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(93, 15);
            lblFechaSorteo.TabIndex = 3;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.Enabled = false;
            txtCantidadParticipantes.Location = new Point(164, 105);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(143, 23);
            txtCantidadParticipantes.TabIndex = 1;
            txtCantidadParticipantes.TextChanged += txtCantidadParticipantes_TextChanged;
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.Location = new Point(16, 113);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(142, 15);
            lblCantidadParticipantes.TabIndex = 5;
            lblCantidadParticipantes.Text = "Cantidad de participantes";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.GradientActiveCaption;
            btnRegistrar.Enabled = false;
            btnRegistrar.Location = new Point(232, 151);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(336, 197);
            Controls.Add(btnRegistrar);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(dtmFecha);
            Controls.Add(txtNombre);
            Controls.Add(lblNombreSorteo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "appSorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreSorteo;
        private TextBox txtNombre;
        private DateTimePicker dtmFecha;
        private Label lblFechaSorteo;
        private TextBox txtCantidadParticipantes;
        private Label lblCantidadParticipantes;
        private Button btnRegistrar;
    }
}
