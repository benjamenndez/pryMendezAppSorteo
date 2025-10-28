namespace pryMendezAppSorteo
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("sorteo registrado");


        }

        private void txtCantidadParticipantes_TextChanged(object sender, EventArgs e)
        {
            if (txtCantidadParticipantes.Text == "")
            {
                btnRegistrar.Enabled = false; 
            }
            else
            {
                btnRegistrar.Enabled=true;
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                txtCantidadParticipantes.Enabled = false;
            }
            else
            {
                txtCantidadParticipantes.Enabled = true;
            }
        }
    }
}
