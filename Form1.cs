namespace Tabuada
{
    public partial class frmTabuada : Form
    {
        public frmTabuada()
        {
            InitializeComponent();
            txtValorTabuada.KeyPress += SomenteNumeros_KeyPress;
        }

        private void SomenteNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnVerTabuada_Click(object sender, EventArgs e)
        {
            listValoresTabuada.Items.Clear();

            int numeroTabuada = 0;
            int resultadoTabuada = 0;
            int totalValoresTabuada = 10;

            if (int.TryParse(txtValorTabuada.Text, out numeroTabuada))
            {
                for (int i = 0; i <= totalValoresTabuada; i++)
                {
                    resultadoTabuada = numeroTabuada * i;

                    listValoresTabuada.Items.Add($"{numeroTabuada} x {i} = {resultadoTabuada}");
                }
            }
            else
            {
                MessageBox.Show("Digite apenas Números no campo de Qual Tabuada Deseja ver!", "Erro de Conversão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimparTela_Click(object sender, EventArgs e)
        {
            txtValorTabuada.Clear();
            listValoresTabuada.Items.Clear();
        }
    }
}
